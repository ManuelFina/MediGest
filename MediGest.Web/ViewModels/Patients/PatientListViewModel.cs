
using MediGest.Web.Models.Entities;

namespace MediGest.Web.ViewModels.Patients;

public class PatientListViewModel
{
    public IEnumerable<Patient> Patients { get; set; }
        = new List<Patient>();

    public string? SearchTerm { get; set; }

    public int TotalPatients { get; set; }

    public int ActivePatients { get; set; }

    public int InactivePatients { get; set; }

    public int TotalFilteredPatients { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalPages { get; set; } = 1;

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;
}
