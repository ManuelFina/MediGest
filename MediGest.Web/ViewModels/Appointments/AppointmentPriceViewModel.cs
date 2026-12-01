
namespace MediGest.Web.ViewModels.Appointments;

public class AppointmentPriceViewModel
{
    public int PatientId { get; set; }

    public int MedicalServiceId { get; set; }

    public DateOnly AppointmentDate { get; set; }

    public string MedicalServiceName { get; set; } = string.Empty;

    public string? HealthInsuranceName { get; set; }

    public string? HealthPlanName { get; set; }

    public decimal PrivatePrice { get; set; }

    public decimal CoverageAmount { get; set; }

    public decimal PatientAmount { get; set; }

    public bool HasCoverage { get; set; }

    public bool RequiresAuthorization { get; set; }
}
