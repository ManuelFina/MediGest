
using System.Data;
using MediGest.Web.Data;
using MediGest.Web.Exceptions;
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediGest.Web.Services.Implementations;

public class AppointmentBookingService : IAppointmentBookingService
{
    private readonly ApplicationDbContext _context;
    private readonly IAppointmentService _appointmentService;
    private readonly IAppointmentPricingService _pricingService;
    private readonly IInvoiceService _invoiceService;

    public AppointmentBookingService(
        ApplicationDbContext context,
        IAppointmentService appointmentService,
        IAppointmentPricingService pricingService,
        IInvoiceService invoiceService)
    {
        _context = context;
        _appointmentService = appointmentService;
        _pricingService = pricingService;
        _invoiceService = invoiceService;
    }

    public async Task<(Appointment Appointment, Invoice Invoice)> CreateAsync(
        Appointment appointment,
        string changedByUserId,
        string? authorizationNumber)
    {
        if (appointment is null)
            throw new BusinessException(
                "Los datos del turno son obligatorios.");

        if (!appointment.MedicalServiceId.HasValue)
            throw new BusinessException(
                "Debe seleccionar una prestación médica.");

        var pricing = await _pricingService.CalculateAsync(
            appointment.PatientId,
            appointment.MedicalServiceId.Value,
            appointment.AppointmentDate);

        if (pricing.RequiresAuthorization &&
            string.IsNullOrWhiteSpace(authorizationNumber))
        {
            throw new BusinessException(
                "La prestación requiere un número de autorización.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var createdAppointment =
            await _appointmentService.CreateWithinTransactionAsync(
                appointment,
                changedByUserId);

        var affiliation = await _context.PatientAffiliations
            .Where(a =>
                a.PatientId == appointment.PatientId &&
                a.Status == PatientAffiliationStatus.Active &&
                a.IsPrimary &&
                a.ValidFrom <= appointment.AppointmentDate &&
                (!a.ValidTo.HasValue ||
                 a.ValidTo.Value >= appointment.AppointmentDate) &&
                a.HealthPlan.IsActive &&
                a.HealthPlan.HealthInsurance.IsActive)
            .OrderByDescending(a => a.ValidFrom)
            .FirstOrDefaultAsync();

        var invoice = new Invoice
        {
            PatientId = appointment.PatientId,
            PatientAffiliationId = affiliation?.Id,
            IssueDate = DateOnly.FromDateTime(DateTime.Today),
            Status = InvoiceStatus.Pending,
            Details = new List<InvoiceDetail>
            {
                new()
                {
                    MedicalServiceId = appointment.MedicalServiceId.Value,
                    AppointmentId = createdAppointment.Id,
                    ServiceDate = appointment.AppointmentDate,
                    AuthorizationNumber =
                        string.IsNullOrWhiteSpace(authorizationNumber)
                            ? null
                            : authorizationNumber.Trim(),
                    Quantity = 1
                }
            }
        };

        var createdInvoice =
            await _invoiceService.CreateAsync(invoice);

        // La cobertura del 100 % no requiere un pago.
        // El turno pasa directamente a espera de atención.
        if (pricing.PatientAmount == 0m)
        {
            var now = DateTime.UtcNow;

            createdAppointment.Status = AppointmentStatus.Waiting;
            createdAppointment.UpdatedAt = now;

            // No existe saldo a cargo del paciente.
            createdInvoice.Status = InvoiceStatus.Paid;

            _context.AppointmentHistories.Add(
                new AppointmentHistory
                {
                    AppointmentId = createdAppointment.Id,
                    Description =
                        "Paciente presente. Cobertura del 100 %, sin copago. Turno en espera de atención.",
                    ChangedAt = now,
                    ChangedByUserId = changedByUserId
                });

            await _context.SaveChangesAsync();
        }

        await transaction.CommitAsync();

        return (createdAppointment, createdInvoice);
    }
}
