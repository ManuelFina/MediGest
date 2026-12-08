
using MediGest.Web.Data;
using MediGest.Web.Exceptions;
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediGest.Web.Services.Implementations;

public class ProfessionalService : IProfessionalService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<Models.Identity.ApplicationUser> _userManager;

    public ProfessionalService(
        ApplicationDbContext context,
        UserManager<Models.Identity.ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IEnumerable<Professional>> GetAllAsync()
    {
        return await _context.Professionals
            .AsNoTracking()
            .Include(p => p.ApplicationUser)
            .Include(p => p.Specialty)
            .OrderBy(p => p.ApplicationUser.LastName)
            .ThenBy(p => p.ApplicationUser.FirstName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Professional>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        searchTerm = searchTerm.Trim();

        return await _context.Professionals
            .AsNoTracking()
            .Include(p => p.ApplicationUser)
            .Include(p => p.Specialty)
            .Where(p =>
                p.ApplicationUser.FirstName.Contains(searchTerm) ||
                p.ApplicationUser.LastName.Contains(searchTerm) ||
                p.LicenseNumber.Contains(searchTerm) ||
                p.Specialty.Name.Contains(searchTerm))
            .OrderBy(p => p.ApplicationUser.LastName)
            .ThenBy(p => p.ApplicationUser.FirstName)
            .ToListAsync();
    }

    public async Task<Professional?> GetByIdAsync(int id)
    {
        return await _context.Professionals
            .AsNoTracking()
            .Include(p => p.ApplicationUser)
            .Include(p => p.Specialty)
            .Include(p => p.MedicalServices)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Professional?> GetByApplicationUserIdAsync(
        string applicationUserId)
    {
        if (string.IsNullOrWhiteSpace(applicationUserId))
            return null;

        return await _context.Professionals
            .AsNoTracking()
            .Include(p => p.ApplicationUser)
            .Include(p => p.Specialty)
            .FirstOrDefaultAsync(p => p.ApplicationUserId == applicationUserId);
    }

    public async Task<Professional> CreateAsync(
        Professional professional,
        IEnumerable<int> medicalServiceIds)
    {
        NormalizeProfessionalData(professional);

        await ValidateProfessionalAsync(professional);

        var selectedServiceIds = medicalServiceIds
            .Distinct()
            .ToList();

        await ValidateMedicalServicesAsync(
            professional.SpecialtyId,
            selectedServiceIds);

        bool licenseExists = await _context.Professionals
            .AnyAsync(p => p.LicenseNumber == professional.LicenseNumber);

        if (licenseExists)
        {
            throw new BusinessException(
                "Ya existe un profesional registrado con esa matrícula.");
        }

        bool userExists = await _context.Professionals
            .AnyAsync(p => p.ApplicationUserId == professional.ApplicationUserId);

        if (userExists)
        {
            throw new BusinessException(
                "Este usuario ya está vinculado a un profesional.");
        }

        var user = await _userManager.FindByIdAsync(
            professional.ApplicationUserId);

        if (user is null)
            throw new BusinessException("El usuario seleccionado no existe.");

        bool hasDoctorRole = await _userManager.IsInRoleAsync(user, "Doctor");

        if (!hasDoctorRole)
        {
            throw new BusinessException(
                "El usuario seleccionado no tiene el rol de profesional médico.");
        }

        professional.IsActive = true;

        foreach (var medicalServiceId in selectedServiceIds)
        {
            professional.MedicalServices.Add(
                new ProfessionalMedicalService
                {
                    MedicalServiceId = medicalServiceId,
                    Professional = professional
                });
        }

        _context.Professionals.Add(professional);

        await _context.SaveChangesAsync();

        return professional;
    }

    public async Task UpdateAsync(
        Professional professional,
        IEnumerable<int> medicalServiceIds)
    {
        NormalizeProfessionalData(professional);

        var existingProfessional = await _context.Professionals
            .Include(p => p.MedicalServices)
            .FirstOrDefaultAsync(p => p.Id == professional.Id);

        if (existingProfessional is null)
            throw new BusinessException("El profesional no existe.");

        await ValidateProfessionalAsync(professional);

        var selectedServiceIds = medicalServiceIds
            .Distinct()
            .ToList();

        await ValidateMedicalServicesAsync(
            professional.SpecialtyId,
            selectedServiceIds);

        bool licenseExists = await _context.Professionals
            .AnyAsync(p =>
                p.LicenseNumber == professional.LicenseNumber &&
                p.Id != professional.Id);

        if (licenseExists)
        {
            throw new BusinessException(
                "Ya existe otro profesional registrado con esa matrícula.");
        }

        if (existingProfessional.ApplicationUserId != professional.ApplicationUserId)
        {
            throw new BusinessException(
                "No se puede cambiar el usuario vinculado a un profesional.");
        }

        existingProfessional.LicenseNumber = professional.LicenseNumber;
        existingProfessional.SpecialtyId = professional.SpecialtyId;

        _context.ProfessionalMedicalServices.RemoveRange(
            existingProfessional.MedicalServices);

        foreach (var medicalServiceId in selectedServiceIds)
        {
            existingProfessional.MedicalServices.Add(
                new ProfessionalMedicalService
                {
                    ProfessionalId = existingProfessional.Id,
                    MedicalServiceId = medicalServiceId
                });
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeactivateAsync(int id)
    {
        var professional = await _context.Professionals
            .FirstOrDefaultAsync(p => p.Id == id);

        if (professional is null)
            throw new BusinessException("El profesional no existe.");

        if (!professional.IsActive)
        {
            throw new BusinessException(
                "El profesional ya se encuentra inactivo.");
        }

        // Verificar si existen turnos que todavía requieren atención.
        bool hasUnresolvedAppointments = await _context.Appointments
            .AnyAsync(a =>
                a.ProfessionalId == id &&
                (
                    a.Status == AppointmentStatus.Pending ||
                    a.Status == AppointmentStatus.Confirmed ||
                    a.Status == AppointmentStatus.Waiting
                ));

        if (hasUnresolvedAppointments)
        {
            throw new BusinessException(
                "No se puede desactivar el profesional porque tiene turnos pendientes, confirmados o en espera. Debe resolver o cancelar esos turnos antes de continuar.");
        }

        professional.IsActive = false;

        await _context.SaveChangesAsync();
    }

    public async Task ActivateAsync(int id)
    {
        var professional = await _context.Professionals
            .FirstOrDefaultAsync(p => p.Id == id);

        if (professional is null)
            throw new BusinessException("El profesional no existe.");

        if (professional.IsActive)
        {
            throw new BusinessException(
                "El profesional ya se encuentra activo.");
        }

        bool specialtyIsActive = await _context.Specialties
            .AnyAsync(s =>
                s.Id == professional.SpecialtyId &&
                s.IsActive);

        if (!specialtyIsActive)
        {
            throw new BusinessException(
                "No se puede activar el profesional porque su especialidad está inactiva.");
        }

        professional.IsActive = true;

        await _context.SaveChangesAsync();
    }

    private async Task ValidateMedicalServicesAsync(
        int specialtyId,
        List<int> medicalServiceIds)
    {
        if (medicalServiceIds.Count == 0)
            return;

        var validIds = await _context.MedicalServices
            .Where(s =>
                medicalServiceIds.Contains(s.Id) &&
                s.IsActive &&
                s.SpecialtyId == specialtyId)
            .Select(s => s.Id)
            .ToListAsync();

        if (validIds.Count != medicalServiceIds.Count)
        {
            throw new BusinessException(
                "Una o más prestaciones seleccionadas no pertenecen a la especialidad del profesional o están inactivas.");
        }
    }

    private static void NormalizeProfessionalData(Professional professional)
    {
        professional.ApplicationUserId =
            professional.ApplicationUserId?.Trim() ?? string.Empty;

        professional.LicenseNumber =
            professional.LicenseNumber?.Trim() ?? string.Empty;
    }

    private async Task ValidateProfessionalAsync(Professional professional)
    {
        if (string.IsNullOrWhiteSpace(professional.ApplicationUserId))
        {
            throw new BusinessException(
                "Debe seleccionar un usuario.");
        }

        if (string.IsNullOrWhiteSpace(professional.LicenseNumber))
        {
            throw new BusinessException(
                "La matrícula profesional es obligatoria.");
        }

        if (professional.SpecialtyId <= 0)
        {
            throw new BusinessException(
                "Debe seleccionar una especialidad.");
        }

        bool specialtyExists = await _context.Specialties
            .AnyAsync(s =>
                s.Id == professional.SpecialtyId &&
                s.IsActive);

        if (!specialtyExists)
        {
            throw new BusinessException(
                "La especialidad seleccionada no existe o está inactiva.");
        }
    }
}
