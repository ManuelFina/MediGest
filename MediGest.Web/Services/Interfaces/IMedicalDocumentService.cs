
using MediGest.Web.Models.Entities;

namespace MediGest.Web.Services.Interfaces;

public interface IMedicalDocumentService
{
    Task<MedicalDocument> CreateAsync(
        MedicalDocument document,
        int professionalId);

    Task<MedicalDocument?> GetByIdAsync(
        int id,
        int professionalId);

    Task<IEnumerable<MedicalDocument>> GetByClinicalRecordAsync(
        int clinicalRecordId,
        int professionalId);
}
