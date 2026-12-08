
using MediGest.Web.Models.Entities;

namespace MediGest.Web.ViewModels.Appointments;

public class DoctorAppointmentCalendarViewModel
{
    public DateOnly SelectedDate { get; set; }

    public DateOnly WeekStartDate { get; set; }

    public DateOnly WeekEndDate { get; set; }

    public IEnumerable<Appointment> Appointments { get; set; }
        = new List<Appointment>();

    public IEnumerable<DateOnly> WeekDays { get; set; }
        = new List<DateOnly>();

    public int StartHour { get; set; } = 8;

    public int EndHour { get; set; } = 18;

    public string ProfessionalName { get; set; } = string.Empty;

    public int TotalAppointments { get; set; }

    public int WaitingAppointments { get; set; }

    public int CompletedAppointments { get; set; }
}
