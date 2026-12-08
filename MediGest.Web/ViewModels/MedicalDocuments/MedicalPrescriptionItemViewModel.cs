
using System.ComponentModel.DataAnnotations;

namespace MediGest.Web.ViewModels.MedicalDocuments;

public class MedicalPrescriptionItemViewModel
{
    [Required(ErrorMessage = "Ingresá el medicamento.")]
    [StringLength(200)]
    [Display(Name = "Medicamento")]
    public string Medication { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Presentación")]
    public string? Presentation { get; set; }

    [Required(ErrorMessage = "Ingresá la dosis.")]
    [StringLength(200)]
    [Display(Name = "Dosis")]
    public string Dosage { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresá la frecuencia.")]
    [StringLength(200)]
    [Display(Name = "Frecuencia")]
    public string Frequency { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresá la duración.")]
    [StringLength(200)]
    [Display(Name = "Duración")]
    public string Duration { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Indicaciones adicionales")]
    public string? Instructions { get; set; }
}
