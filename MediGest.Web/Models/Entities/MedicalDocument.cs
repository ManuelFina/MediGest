
using System.ComponentModel.DataAnnotations;
using MediGest.Web.Models.Enums;

namespace MediGest.Web.Models.Entities;

public class MedicalDocument
{
    public int Id { get; set; }

    [Required]
    public int ClinicalRecordId { get; set; }

    [Required]
    public MedicalDocumentType DocumentType { get; set; }

    [StringLength(2000)]
    public string? Content { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties

    public ClinicalRecord ClinicalRecord { get; set; } = null!;

    public ICollection<MedicalPrescriptionItem> PrescriptionItems { get; set; }
        = new List<MedicalPrescriptionItem>();
}
