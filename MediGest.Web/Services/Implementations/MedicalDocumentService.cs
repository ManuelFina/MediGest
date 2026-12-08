
using MediGest.Web.Data;
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediGest.Web.Services.Implementations;

public class MedicalDocumentService : IMedicalDocumentService
{
    private readonly ApplicationDbContext _context;

    public MedicalDocumentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MedicalDocument> CreateAsync(
        MedicalDocument document,
        int professionalId)
    {
        if (document == null)
            throw new ArgumentNullException(nameof(document));

        if (professionalId <= 0)
            throw new ArgumentException("Profesional inválido.");

        if (!Enum.IsDefined(document.DocumentType))
            throw new InvalidOperationException(
                "El tipo de documento no es válido.");

        // Verificar que la historia clínica pertenezca al profesional.
        var clinicalRecord = await _context.ClinicalRecords
            .FirstOrDefaultAsync(cr =>
                cr.Id == document.ClinicalRecordId &&
                cr.ProfessionalId == professionalId);

        if (clinicalRecord == null)
            throw new InvalidOperationException(
                "No se encontró la atención o no pertenece al profesional.");

        // Validaciones según el tipo de documento.
        if (document.DocumentType == MedicalDocumentType.Prescription)
        {
            if (document.PrescriptionItems == null ||
                !document.PrescriptionItems.Any())
            {
                throw new InvalidOperationException(
                    "La receta debe contener al menos un medicamento.");
            }

            foreach (var item in document.PrescriptionItems)
            {
                if (string.IsNullOrWhiteSpace(item.Medication) ||
                    string.IsNullOrWhiteSpace(item.Dosage) ||
                    string.IsNullOrWhiteSpace(item.Frequency) ||
                    string.IsNullOrWhiteSpace(item.Duration))
                {
                    throw new InvalidOperationException(
                        "Todos los medicamentos deben tener medicamento, dosis, frecuencia y duración.");
                }
            }

            // Una receta no debe contener texto de constancia.
            document.Content = null;
        }
        else if (document.DocumentType ==
                 MedicalDocumentType.MedicalCertificate)
        {
            if (string.IsNullOrWhiteSpace(document.Content))
                throw new InvalidOperationException(
                    "El contenido de la constancia es obligatorio.");

            if (document.PrescriptionItems != null &&
                document.PrescriptionItems.Any())
            {
                throw new InvalidOperationException(
                    "Una constancia médica no puede contener medicamentos.");
            }
        }

        document.ClinicalRecordId = clinicalRecord.Id;
        document.CreatedAt = DateTime.UtcNow;

        // No se aceptan identificadores de medicamentos enviados
        // desde el formulario.
        foreach (var item in document.PrescriptionItems)
        {
            item.Id = 0;
        }

        _context.MedicalDocuments.Add(document);

        await _context.SaveChangesAsync();

        return document;
    }


    public async Task<MedicalDocument?> GetByIdAsync(
        int id,
        int professionalId)
    {
        return await _context.MedicalDocuments
            .AsNoTracking()
            .Include(md => md.ClinicalRecord)
                .ThenInclude(cr => cr.Patient)
            .Include(md => md.ClinicalRecord)
                .ThenInclude(cr => cr.Professional)
                    .ThenInclude(p => p.ApplicationUser)
            .Include(md => md.ClinicalRecord)
                .ThenInclude(cr => cr.Appointment)
            .Include(md => md.PrescriptionItems)
            .FirstOrDefaultAsync(md =>
                md.Id == id &&
                md.ClinicalRecord.ProfessionalId == professionalId);
    }

    public async Task<IEnumerable<MedicalDocument>> GetByClinicalRecordAsync(
        int clinicalRecordId,
        int professionalId)
    {
        if (clinicalRecordId <= 0 || professionalId <= 0)
            return Enumerable.Empty<MedicalDocument>();

        return await _context.MedicalDocuments
            .AsNoTracking()
            .Include(md => md.PrescriptionItems)
            .Where(md =>
                md.ClinicalRecordId == clinicalRecordId &&
                md.ClinicalRecord.ProfessionalId == professionalId)
            .OrderByDescending(md => md.CreatedAt)
            .ToListAsync();
    }
}
