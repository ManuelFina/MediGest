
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
            throw new BusinessException("Los datos del turno son obligatorios.");

        if (!appointment.MedicalServiceId.HasValue)
            throw new BusinessException("Debe seleccionar una prestación médica.");

        // Calculamos los importes desde el servidor.
        var pricing = await _pricingService.CalculateAsync(
            appointment.PatientId,
            appointment.MedicalServiceId.Value,
            appointment.AppointmentDate);

        // La autorización debe estar disponible antes de emitir la factura.
        if (pricing.RequiresAuthorization &&
            string.IsNullOrWhiteSpace(authorizationNumber))
        {
            throw new BusinessException(
                "La prestación requiere un número de autorización.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        // Creamos el turno dentro de la transacción compartida.
        var createdAppointment =
            await _appointmentService.CreateWithinTransactionAsync(
                appointment,
                changedByUserId);

        // Recuperamos la afiliación principal vigente en la fecha del turno.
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

        // La factura se emite con fecha actual.
        // La prestación conserva la fecha futura del turno.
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
                    AuthorizationNumber = string.IsNullOrWhiteSpace(authorizationNumber)
                        ? null
                        : authorizationNumber.Trim(),
                    Quantity = 1
                }
            }
        };

        var createdInvoice = await _invoiceService.CreateAsync(invoice);

        await transaction.CommitAsync();

        return (createdAppointment, createdInvoice);
    }
}
