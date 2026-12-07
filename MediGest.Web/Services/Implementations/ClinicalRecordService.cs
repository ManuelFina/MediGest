
using MediGest.Web.Data;
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediGest.Web.Services.Implementations;

public class ClinicalRecordService : IClinicalRecordService
{
    private readonly ApplicationDbContext _context;

    public ClinicalRecordService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ClinicalRecord> CreateAsync(
        ClinicalRecord clinicalRecord,
        int professionalId,
        string changedByUserId)
    {
        if (clinicalRecord == null)
            throw new ArgumentNullException(nameof(clinicalRecord));

        if (professionalId <= 0)
            throw new ArgumentException("Profesional inválido.");

        if (string.IsNullOrWhiteSpace(changedByUserId))
            throw new ArgumentException("Usuario inválido.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a =>
                a.Id == clinicalRecord.AppointmentId &&
                a.ProfessionalId == professionalId);

        if (appointment == null)
            throw new InvalidOperationException(
                "No se encontró el turno o no pertenece al profesional.");

        if (appointment.Status != AppointmentStatus.Waiting)
            throw new InvalidOperationException(
                "El turno no está habilitado para registrar una atención.");

        var hasPaymentAuthorization = await _context.InvoiceDetails
            .AnyAsync(detail =>
                detail.AppointmentId == appointment.Id &&
                (
                    detail.PatientAmount == 0m ||
                    _context.Invoices.Any(invoice =>
                        invoice.Id == detail.InvoiceId &&
                        invoice.Status == InvoiceStatus.Paid)
                ));

        if (!hasPaymentAuthorization)
            throw new InvalidOperationException(
                "El turno no tiene habilitada la atención. Verificá el pago.");

        var alreadyExists = await _context.Set<ClinicalRecord>()
            .AnyAsync(cr => cr.AppointmentId == appointment.Id);

        if (alreadyExists)
            throw new InvalidOperationException(
                "Este turno ya tiene una historia clínica registrada.");

        clinicalRecord.PatientId = appointment.PatientId;
        clinicalRecord.ProfessionalId = appointment.ProfessionalId;
        clinicalRecord.CreatedAt = DateTime.UtcNow;
        clinicalRecord.UpdatedAt = null;

        _context.Set<ClinicalRecord>().Add(clinicalRecord);

        appointment.Status = AppointmentStatus.Completed;
        appointment.UpdatedAt = DateTime.UtcNow;

        _context.AppointmentHistories.Add(new AppointmentHistory
        {
            AppointmentId = appointment.Id,
            Description = "Atención médica completada. Historia clínica registrada.",
            ChangedAt = DateTime.UtcNow,
            ChangedByUserId = changedByUserId
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return clinicalRecord;
    }

    public async Task<ClinicalRecord?> GetByAppointmentAsync(
        int appointmentId,
        int professionalId)
    {
        return await _context.Set<ClinicalRecord>()
            .AsNoTracking()
            .Include(cr => cr.Patient)
            .Include(cr => cr.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .FirstOrDefaultAsync(cr =>
                cr.AppointmentId == appointmentId &&
                cr.ProfessionalId == professionalId);
    }

    public async Task<IEnumerable<Patient>> GetPatientsWithClinicalRecordsAsync(
        int professionalId)
    {
        if (professionalId <= 0)
            throw new ArgumentException("Profesional inválido.");

        return await _context.Set<ClinicalRecord>()
            .AsNoTracking()
            .Where(cr => cr.ProfessionalId == professionalId)
            .Select(cr => cr.Patient)
            .Distinct()
            .OrderBy(patient => patient.LastName)
            .ThenBy(patient => patient.FirstName)
            .ToListAsync();
    }

    public async Task<IEnumerable<ClinicalRecord>> GetByPatientAsync(
        int patientId,
        int professionalId)
    {
        if (patientId <= 0 || professionalId <= 0)
            throw new ArgumentException("Paciente o profesional inválido.");

        // El profesional debe haber atendido previamente al paciente.
        var hasAccess = await _context.Set<ClinicalRecord>()
            .AnyAsync(cr =>
                cr.PatientId == patientId &&
                cr.ProfessionalId == professionalId);

        if (!hasAccess)
            return Enumerable.Empty<ClinicalRecord>();

        // Una vez autorizado, obtiene todas las historias del paciente.
        return await _context.Set<ClinicalRecord>()
            .AsNoTracking()
            .Include(cr => cr.Patient)
            .Include(cr => cr.Appointment)
            .Include(cr => cr.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .Where(cr => cr.PatientId == patientId)
            .OrderByDescending(cr => cr.CreatedAt)
            .ToListAsync();
    }
}
