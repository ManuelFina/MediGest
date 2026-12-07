
using System.ComponentModel.DataAnnotations;

namespace MediGest.Web.Models.Entities;

public class ClinicalRecord
{
    public int Id { get; set; }

    [Required]
    public int AppointmentId { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int ProfessionalId { get; set; }

    [Required(ErrorMessage = "El motivo de consulta es obligatorio.")]
    [StringLength(500)]
    public string ConsultationReason { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los síntomas son obligatorios.")]
    [StringLength(2000)]
    public string Symptoms { get; set; } = string.Empty;

    [Required(ErrorMessage = "El diagnóstico es obligatorio.")]
    [StringLength(2000)]
    public string Diagnosis { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tratamiento es obligatorio.")]
    [StringLength(2000)]
    public string Treatment { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Observations { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties

    public Appointment Appointment { get; set; } = null!;

    public Patient Patient { get; set; } = null!;

    public Professional Professional { get; set; } = null!;
}
