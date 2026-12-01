
using MediGest.Web.ViewModels.Appointments;

namespace MediGest.Web.Services.Interfaces;

public interface IAppointmentPricingService
{
    Task<AppointmentPriceViewModel> CalculateAsync(
        int patientId,
        int medicalServiceId,
        DateOnly appointmentDate);
}
