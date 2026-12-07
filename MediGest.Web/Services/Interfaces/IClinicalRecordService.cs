
using MediGest.Web.Models.Entities;

namespace MediGest.Web.Services.Interfaces;

public interface IClinicalRecordService
{
    Task<ClinicalRecord> CreateAsync(
        ClinicalRecord clinicalRecord,
        int professionalId,
        string changedByUserId);

    Task<ClinicalRecord?> GetByAppointmentAsync(
        int appointmentId,
        int professionalId);

    Task<IEnumerable<Patient>> GetPatientsWithClinicalRecordsAsync(
        int professionalId);

    Task<IEnumerable<ClinicalRecord>> GetByPatientAsync(
        int patientId,
        int professionalId);
}
