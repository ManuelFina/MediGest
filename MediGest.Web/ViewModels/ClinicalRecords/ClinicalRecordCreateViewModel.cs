
using System.ComponentModel.DataAnnotations;

namespace MediGest.Web.ViewModels.ClinicalRecords;

public class ClinicalRecordCreateViewModel
{
    [Required]
    public int AppointmentId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public string PatientDocument { get; set; } = string.Empty;

    public DateOnly AppointmentDate { get; set; }

    public TimeOnly StartTime { get; set; }

    [Required(ErrorMessage = "Ingresá el motivo de consulta.")]
    [StringLength(500)]
    [Display(Name = "Motivo de consulta")]
    public string ConsultationReason { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresá los síntomas del paciente.")]
    [StringLength(2000)]
    [Display(Name = "Síntomas")]
    public string Symptoms { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresá el diagnóstico.")]
    [StringLength(2000)]
    [Display(Name = "Diagnóstico")]
    public string Diagnosis { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresá el tratamiento indicado.")]
    [StringLength(2000)]
    [Display(Name = "Tratamiento")]
    public string Treatment { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Observaciones y evolución")]
    public string? Observations { get; set; }
}
