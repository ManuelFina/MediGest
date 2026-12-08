
using MediGest.Web.Data;
using MediGest.Web.Exceptions;
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediGest.Web.Services.Implementations;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;

    public PaymentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Payment>> GetByInvoiceAsync(int invoiceId)
    {
        return await _context.Payments
            .AsNoTracking()
            .Where(payment => payment.InvoiceId == invoiceId)
            .OrderByDescending(payment => payment.PaymentDate)
            .ToListAsync();
    }

    public async Task<Payment> RegisterAsync(
        Payment payment,
        string changedByUserId)
    {
        if (payment is null)
        {
            throw new BusinessException(
                "Los datos del pago son obligatorios.");
        }

        if (string.IsNullOrWhiteSpace(changedByUserId))
        {
            throw new BusinessException(
                "No se pudo identificar al usuario que registra el pago.");
        }

        if (payment.Amount <= 0)
        {
            throw new BusinessException(
                "El importe del pago debe ser mayor a cero.");
        }

        if (!Enum.IsDefined(typeof(PaymentMethod), payment.Method))
        {
            throw new BusinessException(
                "El medio de pago seleccionado no es válido.");
        }

        if (payment.PaymentDate == default)
        {
            throw new BusinessException(
                "La fecha del pago es obligatoria.");
        }

        if (payment.PaymentDate.Date > DateTime.Today)
        {
            throw new BusinessException(
                "La fecha del pago no puede ser futura.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var invoice = await _context.Invoices
            .Include(invoice => invoice.Payments)
            .FirstOrDefaultAsync(invoice =>
                invoice.Id == payment.InvoiceId);

        if (invoice is null)
        {
            throw new BusinessException("La factura no existe.");
        }

        if (invoice.Status == InvoiceStatus.Cancelled)
        {
            throw new BusinessException(
                "No se pueden registrar pagos sobre una factura anulada.");
        }

        if (invoice.Status == InvoiceStatus.Paid)
        {
            throw new BusinessException(
                "La factura ya se encuentra pagada.");
        }

        // Obtener los turnos asociados a la factura.
        var appointmentIds = await _context.InvoiceDetails
            .Where(detail =>
                detail.InvoiceId == invoice.Id &&
                detail.AppointmentId.HasValue)
            .Select(detail => detail.AppointmentId!.Value)
            .ToListAsync();

        var appointments = await _context.Appointments
            .Where(appointment =>
                appointmentIds.Contains(appointment.Id))
            .ToListAsync();

        // Verificar que los turnos sigan siendo válidos para el cobro.
        var hasInvalidAppointments = appointments.Any(appointment =>
            appointment.Status != AppointmentStatus.Pending &&
            appointment.Status != AppointmentStatus.Waiting &&
            appointment.Status != AppointmentStatus.Completed);

        if (hasInvalidAppointments)
        {
            throw new BusinessException(
                "No se puede registrar el pago porque uno o más turnos asociados están confirmados, cancelados o tienen inasistencia. Verifique el estado de los turnos antes de continuar.");
        }

        var paidAmount = invoice.Payments.Sum(p => p.Amount);
        var pendingAmount = invoice.PatientAmount - paidAmount;

        if (pendingAmount <= 0)
        {
            throw new BusinessException(
                "La factura no tiene saldo pendiente.");
        }

        if (Math.Round(payment.Amount, 2) != Math.Round(pendingAmount, 2))
        {
            throw new BusinessException(
                $"Debe registrar el importe total pendiente de ${pendingAmount:N2}.");
        }

        var newPayment = new Payment
        {
            InvoiceId = invoice.Id,
            PaymentDate = payment.PaymentDate,
            Amount = Math.Round(pendingAmount, 2),
            Method = payment.Method,
            Reference = string.IsNullOrWhiteSpace(payment.Reference)
                ? null
                : payment.Reference.Trim(),
            Notes = string.IsNullOrWhiteSpace(payment.Notes)
                ? null
                : payment.Notes.Trim()
        };

        _context.Payments.Add(newPayment);

        // La factura queda completamente pagada.
        invoice.Status = InvoiceStatus.Paid;

        var now = DateTime.UtcNow;

        foreach (var appointment in appointments)
        {
            if (appointment.Status != AppointmentStatus.Pending)
            {
                continue;
            }

            // El pago también indica que el paciente llegó.
            appointment.Status = AppointmentStatus.Waiting;
            appointment.UpdatedAt = now;

            _context.AppointmentHistories.Add(new AppointmentHistory
            {
                AppointmentId = appointment.Id,
                Description =
                    "Pago registrado. Paciente presente y en espera de atención.",
                ChangedAt = now,
                ChangedByUserId = changedByUserId
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return newPayment;
    }
}
