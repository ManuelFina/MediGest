
using MediGest.Web.Data;
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Services.Interfaces;
using MediGest.Web.ViewModels.Appointments;
using Microsoft.EntityFrameworkCore;

namespace MediGest.Web.Services.Implementations;

public class AppointmentPricingService : IAppointmentPricingService
{
    private readonly ApplicationDbContext _context;

    public AppointmentPricingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AppointmentPriceViewModel> CalculateAsync(
        int patientId,
        int medicalServiceId,
        DateOnly appointmentDate)
    {
        if (patientId <= 0)
            throw new ArgumentException("El paciente seleccionado no es válido.");

        if (medicalServiceId <= 0)
            throw new ArgumentException("La prestación seleccionada no es válida.");

        if (appointmentDate == default)
            throw new ArgumentException("La fecha del turno es obligatoria.");

        var patientExists = await _context.Patients
            .AnyAsync(p => p.Id == patientId && p.IsActive);

        if (!patientExists)
            throw new InvalidOperationException(
                "El paciente no existe o se encuentra inactivo.");

        var medicalService = await _context.MedicalServices
            .AsNoTracking()
            .FirstOrDefaultAsync(s =>
                s.Id == medicalServiceId &&
                s.IsActive);

        if (medicalService is null)
            throw new InvalidOperationException(
                "La prestación no existe o se encuentra inactiva.");

        var result = new AppointmentPriceViewModel
        {
            PatientId = patientId,
            MedicalServiceId = medicalService.Id,
            AppointmentDate = appointmentDate,
            MedicalServiceName = medicalService.Name,
            PrivatePrice = medicalService.PrivatePrice,
            CoverageAmount = 0,
            PatientAmount = medicalService.PrivatePrice,
            HasCoverage = false
        };

        var affiliation = await _context.PatientAffiliations
            .AsNoTracking()
            .Include(a => a.HealthPlan)
                .ThenInclude(p => p.HealthInsurance)
            .Where(a =>
                a.PatientId == patientId &&
                a.Status == PatientAffiliationStatus.Active &&
                a.IsPrimary &&
                a.ValidFrom <= appointmentDate &&
                (!a.ValidTo.HasValue || a.ValidTo.Value >= appointmentDate) &&
                a.HealthPlan.IsActive &&
                a.HealthPlan.HealthInsurance.IsActive)
            .OrderByDescending(a => a.ValidFrom)
            .FirstOrDefaultAsync();

        if (affiliation is null)
            return result;

        var tariff = await _context.HealthPlanTariffs
            .AsNoTracking()
            .Where(t =>
                t.HealthPlanId == affiliation.HealthPlanId &&
                t.MedicalServiceId == medicalServiceId &&
                t.ValidFrom <= appointmentDate &&
                (!t.ValidTo.HasValue || t.ValidTo.Value >= appointmentDate))
            .OrderByDescending(t => t.ValidFrom)
            .FirstOrDefaultAsync();

        if (tariff is null)
            return result;

        var coverageAmount = Math.Min(
            tariff.Amount,
            medicalService.PrivatePrice);

        result.HealthInsuranceName =
            affiliation.HealthPlan.HealthInsurance.Name;

        result.HealthPlanName = affiliation.HealthPlan.Name;
        result.CoverageAmount = coverageAmount;
        result.PatientAmount =
            medicalService.PrivatePrice - coverageAmount;

        result.HasCoverage = true;

        result.RequiresAuthorization =
            affiliation.HealthPlan.RequiresAuthorization ||
            tariff.RequiresAuthorization;

        return result;
    }
}
