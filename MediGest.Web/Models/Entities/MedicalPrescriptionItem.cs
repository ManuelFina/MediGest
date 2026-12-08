
using System.ComponentModel.DataAnnotations;

namespace MediGest.Web.Models.Entities;

public class MedicalPrescriptionItem
{
    public int Id { get; set; }

    [Required]
    public int MedicalDocumentId { get; set; }

    [Required(ErrorMessage = "El medicamento es obligatorio.")]
    [StringLength(200)]
    public string Medication { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Presentation { get; set; }

    [Required(ErrorMessage = "La dosis es obligatoria.")]
    [StringLength(200)]
    public string Dosage { get; set; } = string.Empty;

    [Required(ErrorMessage = "La frecuencia es obligatoria.")]
    [StringLength(200)]
    public string Frequency { get; set; } = string.Empty;

    [Required(ErrorMessage = "La duración es obligatoria.")]
    [StringLength(200)]
    public string Duration { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Instructions { get; set; }

    // Navigation property

    public MedicalDocument MedicalDocument { get; set; } = null!;
}
