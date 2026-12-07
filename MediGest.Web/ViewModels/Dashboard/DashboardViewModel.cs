using MediGest.Web.ViewModels.Appointments;

namespace MediGest.Web.ViewModels.Dashboard;

public class DashboardViewModel
{
    public AdminDashboardViewModel? AdminDashboard { get; set; }

    public ReceptionistDashboardViewModel? ReceptionistDashboard { get; set; }

    public DailyAgendaViewModel? DoctorAgenda { get; set; }
}