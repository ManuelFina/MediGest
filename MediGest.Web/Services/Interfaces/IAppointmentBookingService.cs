
using MediGest.Web.Models.Entities;

namespace MediGest.Web.Services.Interfaces;

public interface IAppointmentBookingService
{
    Task<(Appointment Appointment, Invoice Invoice)> CreateAsync(
        Appointment appointment,
        string changedByUserId,
        string? authorizationNumber);
}
