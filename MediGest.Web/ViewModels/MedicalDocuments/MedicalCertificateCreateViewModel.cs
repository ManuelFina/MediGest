
using System.ComponentModel.DataAnnotations;

namespace MediGest.Web.ViewModels.MedicalDocuments;

public class MedicalCertificateCreateViewModel
{
    [Required]
    public int ClinicalRecordId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public string PatientDocument { get; set; } = string.Empty;

    public DateOnly AppointmentDate { get; set; }

    public string ProfessionalName { get; set; } = string.Empty;

    public string ProfessionalLicenseNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresá el contenido de la constancia.")]
    [StringLength(2000)]
    [Display(Name = "Contenido de la constancia")]
    public string Content { get; set; } = string.Empty;
}
