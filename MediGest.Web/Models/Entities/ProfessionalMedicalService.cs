
namespace MediGest.Web.Models.Entities;

public class ProfessionalMedicalService
{
    public int ProfessionalId { get; set; }

    public Professional Professional { get; set; } = null!;

    public int MedicalServiceId { get; set; }

    public MedicalService MedicalService { get; set; } = null!;
}
