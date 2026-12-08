
using System.ComponentModel.DataAnnotations;

namespace MediGest.Web.ViewModels.MedicalDocuments;

public class MedicalPrescriptionCreateViewModel
{
    [Required]
    public int ClinicalRecordId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public string PatientDocument { get; set; } = string.Empty;

    public DateOnly AppointmentDate { get; set; }

    public string ProfessionalName { get; set; } = string.Empty;

    public string ProfessionalLicenseNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "La receta debe contener al menos un medicamento.")]
    [MinLength(1, ErrorMessage = "Agregá al menos un medicamento.")]
    public List<MedicalPrescriptionItemViewModel> Items { get; set; }
        = new();
}
