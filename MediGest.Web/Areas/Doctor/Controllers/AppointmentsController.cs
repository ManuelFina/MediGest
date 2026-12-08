
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Models.Identity;
using MediGest.Web.Services.Interfaces;
using MediGest.Web.ViewModels.ClinicalRecords;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediGest.Web.Areas.Doctor.Controllers;

[Area("Doctor")]
[Authorize(Roles = ApplicationRoles.Doctor)]
public class AppointmentsController : Controller
{
    private readonly IAppointmentService _appointmentService;
    private readonly IProfessionalService _professionalService;
    private readonly IClinicalRecordService _clinicalRecordService;

    public AppointmentsController(
        IAppointmentService appointmentService,
        IProfessionalService professionalService,
        IClinicalRecordService clinicalRecordService)
    {
        _appointmentService = appointmentService;
        _professionalService = professionalService;
        _clinicalRecordService = clinicalRecordService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? date)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var selectedDate = date ??
            DateOnly.FromDateTime(DateTime.Today);

        var appointments = await _appointmentService.GetByProfessionalAsync(
            professional.Id,
            selectedDate);

        ViewBag.SelectedDate = selectedDate;
        ViewBag.ProfessionalName =
            $"{professional.ApplicationUser.LastName}, " +
            $"{professional.ApplicationUser.FirstName}";

        return View(appointments);
    }

    [HttpGet]
    public async Task<IActionResult> ClinicalRecords()
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var patients =
            await _clinicalRecordService.GetPatientsWithClinicalRecordsAsync(
                professional.Id);

        return View(patients);
    }

    [HttpGet]
    public async Task<IActionResult> PatientHistory(int id)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var clinicalRecords =
            (await _clinicalRecordService.GetByPatientAsync(
                id,
                professional.Id))
            .Where(cr => cr.ProfessionalId == professional.Id)
            .ToList();

        if (!clinicalRecords.Any())
            return NotFound();

        ViewBag.Patient = clinicalRecords.First().Patient;
        ViewBag.CurrentProfessionalId = professional.Id;

        return View(clinicalRecords);
    }

    [HttpGet]
    public async Task<IActionResult> StartAttention(int id)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var appointment = await _appointmentService.GetByIdAsync(id);

        if (appointment is null ||
            appointment.ProfessionalId != professional.Id)
        {
            return NotFound();
        }

        if (appointment.Status != AppointmentStatus.Waiting)
        {
            TempData["Error"] =
                "El turno no está habilitado para iniciar la atención.";

            return RedirectToAction(nameof(Index));
        }

        var viewModel = new ClinicalRecordCreateViewModel
        {
            AppointmentId = appointment.Id,
            AppointmentDate = appointment.AppointmentDate,
            StartTime = appointment.StartTime
        };

        return View("CreateClinicalRecord", viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartAttention(
        ClinicalRecordCreateViewModel viewModel)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var appointment = await _appointmentService.GetByIdAsync(
            viewModel.AppointmentId);

        if (appointment is null ||
            appointment.ProfessionalId != professional.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            PopulateAppointmentData(viewModel, appointment);
            return View("CreateClinicalRecord", viewModel);
        }

        var clinicalRecord = new ClinicalRecord
        {
            AppointmentId = viewModel.AppointmentId,
            ConsultationReason = viewModel.ConsultationReason,
            Symptoms = viewModel.Symptoms,
            Diagnosis = viewModel.Diagnosis,
            Treatment = viewModel.Treatment,
            Observations = viewModel.Observations
        };

        try
        {
            await _clinicalRecordService.CreateAsync(
                clinicalRecord,
                professional.Id,
                GetCurrentUserId());

            // Recuperamos la historia clínica recién creada.
            var savedClinicalRecord =
                await _clinicalRecordService.GetByAppointmentAsync(
                    appointment.Id,
                    professional.Id);

            if (savedClinicalRecord is null)
            {
                TempData["Warning"] =
                    "La atención fue registrada, pero no se pudo abrir la gestión de documentos.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] =
                "Atención registrada correctamente. Ahora podés generar los documentos médicos.";

            return RedirectToAction(
                "Documents",
                "MedicalDocuments",
                new
                {
                    area = "Doctor",
                    clinicalRecordId = savedClinicalRecord.Id
                });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            PopulateAppointmentData(viewModel, appointment);

            return View("CreateClinicalRecord", viewModel);
        }
    }

    private void PopulateAppointmentData(
        ClinicalRecordCreateViewModel viewModel,
        Appointment appointment)
    {
        viewModel.AppointmentDate = appointment.AppointmentDate;
        viewModel.StartTime = appointment.StartTime;
    }

    private async Task<Professional?> GetCurrentProfessionalAsync()
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return null;

        return await _professionalService
            .GetByApplicationUserIdAsync(userId);
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? string.Empty;
    }
}
