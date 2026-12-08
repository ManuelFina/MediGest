
using System.Data;
using MediGest.Web.Data;
using MediGest.Web.Exceptions;
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediGest.Web.Services.Implementations;

public class AppointmentService : IAppointmentService
{
    private readonly ApplicationDbContext _context;
    private readonly IAppointmentAvailabilityService _availabilityService;

    public AppointmentService(
        ApplicationDbContext context,
        IAppointmentAvailabilityService availabilityService)
    {
        _context = context;
        _availabilityService = availabilityService;
    }

    public async Task<IEnumerable<Appointment>> GetAllAsync()
    {
        await MarkExpiredAppointmentsAsNoShowAsync();

        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByDateAsync(DateOnly date)
    {
        await MarkExpiredAppointmentsAsNoShowAsync();

        var appointmentIds = await _context.Database
            .SqlQuery<int>(
                $"EXEC sp_GetAppointmentsByDate @AppointmentDate = {date.ToDateTime(TimeOnly.MinValue)}")
            .ToListAsync();

        if (appointmentIds.Count == 0)
            return Enumerable.Empty<Appointment>();

        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .Where(a => appointmentIds.Contains(a.Id))
            .OrderBy(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByProfessionalAsync(
        int professionalId,
        DateOnly? date = null)
    {
        await MarkExpiredAppointmentsAsNoShowAsync();

        var query = _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .Where(a => a.ProfessionalId == professionalId);

        if (date.HasValue)
        {
            query = query.Where(a => a.AppointmentDate == date.Value);
        }

        return await query
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByProfessionalBetweenDatesAsync(
        int professionalId,
        DateOnly startDate,
        DateOnly endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentException(
                "La fecha de inicio no puede ser posterior a la fecha de finalización.");
        }

        await MarkExpiredAppointmentsAsNoShowAsync();

        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .Where(a =>
                a.ProfessionalId == professionalId &&
                a.AppointmentDate >= startDate &&
                a.AppointmentDate <= endDate)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetReadyForDoctorAsync(
        int professionalId,
        DateOnly? date = null)
    {
        await MarkExpiredAppointmentsAsNoShowAsync();

        var query = _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .Where(a =>
                a.ProfessionalId == professionalId &&
                a.Status == AppointmentStatus.Waiting &&
                _context.InvoiceDetails.Any(detail =>
                    detail.AppointmentId == a.Id &&
                    (
                        detail.PatientAmount == 0m ||
                        _context.Invoices.Any(invoice =>
                            invoice.Id == detail.InvoiceId &&
                            invoice.Status == InvoiceStatus.Paid)
                    )));

        if (date.HasValue)
        {
            query = query.Where(a =>
                a.AppointmentDate == date.Value);
        }

        return await query
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .Where(a =>
                a.PatientId == patientId &&
                a.AppointmentDate >= today)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .Include(a => a.History)
                .ThenInclude(h => h.ChangedByUser)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Appointment> CreateAsync(
        Appointment appointment,
        string changedByUserId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var createdAppointment = await CreateWithinTransactionAsync(
            appointment,
            changedByUserId);

        await transaction.CommitAsync();

        return createdAppointment;
    }

    // Utilizado por AppointmentBookingService.
    // No abre ni confirma una transacción propia.
    public async Task<Appointment> CreateWithinTransactionAsync(
        Appointment appointment,
        string changedByUserId)
    {
        if (_context.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException(
                "La creación del turno requiere una transacción activa.");
        }

        if (appointment is null)
        {
            throw new BusinessException(
                "Los datos del turno son obligatorios.");
        }

        ValidateUserId(changedByUserId);
        ValidateAppointmentDate(appointment.AppointmentDate);
        ValidateAppointmentTime(
            appointment.AppointmentDate,
            appointment.StartTime);

        appointment.Status = AppointmentStatus.Pending;

        if (!appointment.MedicalServiceId.HasValue)
        {
            throw new BusinessException(
                "Debe seleccionar una prestación médica.");
        }

        var patient = await _context.Patients
            .FirstOrDefaultAsync(p =>
                p.Id == appointment.PatientId &&
                p.IsActive);

        if (patient is null)
        {
            throw new BusinessException(
                "El paciente no existe o se encuentra inactivo.");
        }

        var professional = await _context.Professionals
            .FirstOrDefaultAsync(p =>
                p.Id == appointment.ProfessionalId &&
                p.IsActive);

        if (professional is null)
        {
            throw new BusinessException(
                "El profesional no existe o se encuentra inactivo.");
        }

        var medicalService = await _context.MedicalServices
            .FirstOrDefaultAsync(s =>
                s.Id == appointment.MedicalServiceId.Value &&
                s.IsActive);

        if (medicalService is null)
        {
            throw new BusinessException(
                "La prestación médica no existe o se encuentra inactiva.");
        }

        if (medicalService.SpecialtyId != professional.SpecialtyId)
        {
            throw new BusinessException(
                "La prestación seleccionada no corresponde a la especialidad del profesional.");
        }

        var schedule = await GetActiveScheduleAsync(
            appointment.ProfessionalId,
            appointment.AppointmentDate);

        if (schedule is null)
        {
            throw new BusinessException(
                "El profesional no tiene una agenda activa para esa fecha.");
        }

        var availableSlots =
            await _availabilityService.GetAvailableSlotsAsync(
                appointment.ProfessionalId,
                appointment.AppointmentDate);

        if (!availableSlots.Contains(appointment.StartTime))
        {
            throw new BusinessException(
                "El horario seleccionado ya no está disponible.");
        }

        appointment.EndTime = appointment.StartTime.AddMinutes(
            schedule.AppointmentDurationMinutes);

        await ValidatePatientAvailabilityAsync(
            appointment.PatientId,
            appointment.AppointmentDate,
            appointment.StartTime,
            appointment.EndTime);

        appointment.CreatedAt = DateTime.UtcNow;
        appointment.UpdatedAt = null;

        appointment.History.Add(new AppointmentHistory
        {
            Description = "Turno asignado. Pendiente de pago.",
            ChangedAt = DateTime.UtcNow,
            ChangedByUserId = changedByUserId
        });

        _context.Appointments.Add(appointment);

        await _context.SaveChangesAsync();

        return appointment;
    }

    public async Task ConfirmAsync(int id, string changedByUserId)
    {
        await ChangeStatusAsync(
            id,
            AppointmentStatus.Confirmed,
            "Turno confirmado.",
            changedByUserId,
            false,
            AppointmentStatus.Pending);
    }

    public async Task MarkAsWaitingAsync(int id, string changedByUserId)
    {
        await ChangeStatusAsync(
            id,
            AppointmentStatus.Waiting,
            "El paciente llegó al consultorio. Se encuentra en espera.",
            changedByUserId,
            false,
            AppointmentStatus.Confirmed);
    }

    public async Task CancelAsync(
        int id,
        string reason,
        string changedByUserId)
    {
        ValidateUserId(changedByUserId);

        reason = reason?.Trim() ?? string.Empty;

        if (reason.Length > 250)
        {
            throw new BusinessException(
                "El motivo de cancelación no puede superar los 250 caracteres.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            throw new BusinessException("El turno no existe.");
        }

        if (appointment.Status != AppointmentStatus.Pending &&
            appointment.Status != AppointmentStatus.Confirmed)
        {
            throw new BusinessException(
                "No se puede cancelar un turno que ya fue cancelado, completado, puesto en espera o marcado como ausente.");
        }

        // Buscar la factura asociada al turno.
        var invoiceDetail = await _context.InvoiceDetails
            .Include(d => d.Invoice)
                .ThenInclude(i => i.Payments)
            .Include(d => d.Invoice)
                .ThenInclude(i => i.Details)
            .FirstOrDefaultAsync(d => d.AppointmentId == id);

        if (invoiceDetail is not null)
        {
            var invoice = invoiceDetail.Invoice;

            // No permitir la cancelación automática si ya existen pagos.
            if (invoice.Payments.Any())
            {
                throw new BusinessException(
                    "No se puede cancelar el turno porque su factura ya tiene pagos registrados. Debe resolver primero la situación de facturación.");
            }

            // Si la factura todavía no está anulada, validar su estado.
            if (invoice.Status != InvoiceStatus.Cancelled)
            {
                if (invoice.Status != InvoiceStatus.Pending)
                {
                    throw new BusinessException(
                        "No se puede cancelar el turno porque su factura ya no se encuentra pendiente.");
                }

                // Evitar anular otras prestaciones de la misma factura.
                if (invoice.Details.Count != 1)
                {
                    throw new BusinessException(
                        "No se puede cancelar el turno automáticamente porque su factura incluye otras prestaciones. Debe resolver primero la facturación.");
                }

                invoice.Status = InvoiceStatus.Cancelled;
            }
        }

        // Cancelar el turno.
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.UpdatedAt = DateTime.UtcNow;

        var description = string.IsNullOrWhiteSpace(reason)
            ? "Turno cancelado."
            : $"Turno cancelado. Motivo: {reason}";

        appointment.History.Add(new AppointmentHistory
        {
            Description = description,
            ChangedAt = DateTime.UtcNow,
            ChangedByUserId = changedByUserId
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task RescheduleAsync(
        int id,
        DateOnly newDate,
        TimeOnly newStartTime,
        string changedByUserId)
    {
        ValidateUserId(changedByUserId);
        ValidateAppointmentDate(newDate);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            throw new BusinessException("El turno no existe.");
        }

        if (appointment.Status != AppointmentStatus.Pending &&
            appointment.Status != AppointmentStatus.Confirmed)
        {
            throw new BusinessException(
                "No se puede reprogramar un turno que ya fue cancelado, completado, puesto en espera o marcado como ausente.");
        }

        if (appointment.AppointmentDate == newDate &&
            appointment.StartTime == newStartTime)
        {
            await transaction.CommitAsync();
            return;
        }

        ValidateAppointmentTime(newDate, newStartTime);

        var schedule = await GetActiveScheduleAsync(
            appointment.ProfessionalId,
            newDate);

        if (schedule is null)
        {
            throw new BusinessException(
                "El profesional no tiene una agenda activa para esa fecha.");
        }

        var availableSlots =
            await _availabilityService.GetAvailableSlotsAsync(
                appointment.ProfessionalId,
                newDate,
                appointment.Id);

        if (!availableSlots.Contains(newStartTime))
        {
            throw new BusinessException(
                "El nuevo horario seleccionado no está disponible.");
        }

        var newEndTime = newStartTime.AddMinutes(
            schedule.AppointmentDurationMinutes);

        await ValidatePatientAvailabilityAsync(
            appointment.PatientId,
            newDate,
            newStartTime,
            newEndTime,
            appointment.Id);

        var oldDate = appointment.AppointmentDate;
        var oldStartTime = appointment.StartTime;

        appointment.AppointmentDate = newDate;
        appointment.StartTime = newStartTime;
        appointment.EndTime = newEndTime;
        appointment.UpdatedAt = DateTime.UtcNow;

        appointment.History.Add(new AppointmentHistory
        {
            Description =
                $"Turno reprogramado de {oldDate:dd/MM/yyyy} {oldStartTime:HH:mm} " +
                $"a {newDate:dd/MM/yyyy} {newStartTime:HH:mm}.",

            ChangedAt = DateTime.UtcNow,
            ChangedByUserId = changedByUserId
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task CompleteAsync(int id, string changedByUserId)
    {
        ValidateUserId(changedByUserId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            throw new BusinessException("El turno no existe.");
        }

        if (appointment.Status != AppointmentStatus.Waiting)
        {
            throw new BusinessException(
                "Solo se pueden completar turnos cuyos pacientes se encuentren en espera.");
        }

        var paymentIsResolved = await _context.InvoiceDetails
            .AnyAsync(detail =>
                detail.AppointmentId == id &&
                (
                    detail.PatientAmount == 0m ||
                    _context.Invoices.Any(invoice =>
                        invoice.Id == detail.InvoiceId &&
                        invoice.Status == InvoiceStatus.Paid)
                ));

        if (!paymentIsResolved)
        {
            throw new BusinessException(
                "No se puede completar la atención porque el pago todavía está pendiente.");
        }

        appointment.Status = AppointmentStatus.Completed;
        appointment.UpdatedAt = DateTime.UtcNow;

        appointment.History.Add(new AppointmentHistory
        {
            Description = "Atención médica completada.",
            ChangedAt = DateTime.UtcNow,
            ChangedByUserId = changedByUserId
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task MarkAsNoShowAsync(int id, string changedByUserId)
    {
        await ChangeStatusAsync(
            id,
            AppointmentStatus.NoShow,
            "Paciente ausente.",
            changedByUserId,
            true,
            AppointmentStatus.Confirmed);
    }

    // Marca automáticamente como ausentes los turnos cuyo horario
    // de finalización ya pasó y que siguen pendientes o en espera.
    private async Task MarkExpiredAppointmentsAsNoShowAsync()
    {
        var now = DateTime.Now;

        var currentDate = DateOnly.FromDateTime(now);
        var currentTime = TimeOnly.FromDateTime(now);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var expiredAppointments = await _context.Appointments
            .Where(a =>
                (a.Status == AppointmentStatus.Pending ||
                 a.Status == AppointmentStatus.Waiting) &&
                (a.AppointmentDate < currentDate ||
                 (a.AppointmentDate == currentDate &&
                  a.EndTime <= currentTime)))
            .ToListAsync();

        if (!expiredAppointments.Any())
        {
            await transaction.CommitAsync();
            return;
        }

        var changedAt = DateTime.UtcNow;

        foreach (var appointment in expiredAppointments)
        {
            appointment.Status = AppointmentStatus.NoShow;
            appointment.UpdatedAt = changedAt;

            appointment.History.Add(new AppointmentHistory
            {
                Description =
                    "Turno marcado como ausente automáticamente por vencimiento del horario.",
                ChangedAt = changedAt,
                ChangedByUserId = null
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private async Task ChangeStatusAsync(
        int id,
        AppointmentStatus newStatus,
        string description,
        string changedByUserId,
        bool requireAppointmentEndPassed = false,
        params AppointmentStatus[] allowedStatuses)
    {
        ValidateUserId(changedByUserId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            throw new BusinessException("El turno no existe.");
        }

        if (!allowedStatuses.Contains(appointment.Status))
        {
            throw new BusinessException(
                "No se puede realizar esta operación con el estado actual del turno.");
        }

        if (requireAppointmentEndPassed)
        {
            var now = DateTime.Now;
            var currentDate = DateOnly.FromDateTime(now);
            var currentTime = TimeOnly.FromDateTime(now);

            var appointmentHasEnded =
                appointment.AppointmentDate < currentDate ||
                (appointment.AppointmentDate == currentDate &&
                 appointment.EndTime <= currentTime);

            if (!appointmentHasEnded)
            {
                throw new BusinessException(
                    "No se puede marcar como ausente a un paciente antes de finalizar el horario del turno.");
            }
        }

        appointment.Status = newStatus;
        appointment.UpdatedAt = DateTime.UtcNow;

        appointment.History.Add(new AppointmentHistory
        {
            Description = description,
            ChangedAt = DateTime.UtcNow,
            ChangedByUserId = changedByUserId
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private async Task<ProfessionalSchedule?> GetActiveScheduleAsync(
        int professionalId,
        DateOnly date)
    {
        var professionalIsActive = await _context.Professionals
            .AnyAsync(p =>
                p.Id == professionalId &&
                p.IsActive);

        if (!professionalIsActive)
            return null;

        return await _context.ProfessionalSchedules
            .Include(s => s.ScheduleDays)
            .FirstOrDefaultAsync(s =>
                s.ProfessionalId == professionalId &&
                s.IsActive &&
                s.StartDate <= date &&
                s.EndDate >= date);
    }

    private async Task ValidatePatientAvailabilityAsync(
        int patientId,
        DateOnly date,
        TimeOnly startTime,
        TimeOnly endTime,
        int? excludedAppointmentId = null)
    {
        var hasConflict = await _context.Appointments.AnyAsync(a =>
            a.PatientId == patientId &&
            a.AppointmentDate == date &&
            a.Status != AppointmentStatus.Cancelled &&
            (!excludedAppointmentId.HasValue ||
             a.Id != excludedAppointmentId.Value) &&
            startTime < a.EndTime &&
            endTime > a.StartTime);

        if (hasConflict)
        {
            throw new BusinessException(
                "El paciente ya tiene otro turno en ese horario.");
        }
    }

    private static void ValidateAppointmentDate(DateOnly date)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (date == default)
        {
            throw new BusinessException(
                "Debe indicar una fecha válida para el turno.");
        }

        if (date < today)
        {
            throw new BusinessException(
                "No se pueden asignar o reprogramar turnos en fechas pasadas.");
        }
    }

    private static void ValidateAppointmentTime(
        DateOnly date,
        TimeOnly startTime)
    {
        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);
        var currentTime = TimeOnly.FromDateTime(now);

        if (date == today && startTime <= currentTime)
        {
            throw new BusinessException(
                "No se puede asignar un turno en un horario que ya pasó.");
        }
    }

    private static void ValidateUserId(string changedByUserId)
    {
        if (string.IsNullOrWhiteSpace(changedByUserId))
        {
            throw new BusinessException(
                "No se pudo identificar al usuario que realiza la operación.");
        }
    }
}
