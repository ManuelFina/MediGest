
using MediGest.Web.Data;
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Models.Identity;
using MediGest.Web.Services.Interfaces;
using MediGest.Web.ViewModels.MedicalDocuments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Security.Claims;

namespace MediGest.Web.Areas.Doctor.Controllers;

[Area("Doctor")]
[Authorize(Roles = ApplicationRoles.Doctor)]
public class MedicalDocumentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IMedicalDocumentService _medicalDocumentService;
    private readonly IProfessionalService _professionalService;

    public MedicalDocumentsController(
        ApplicationDbContext context,
        IMedicalDocumentService medicalDocumentService,
        IProfessionalService professionalService)
    {
        _context = context;
        _medicalDocumentService = medicalDocumentService;
        _professionalService = professionalService;
    }

    [HttpGet]
    public async Task<IActionResult> CreatePrescription(int clinicalRecordId)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var clinicalRecord = await GetClinicalRecordAsync(
            clinicalRecordId,
            professional.Id);

        if (clinicalRecord is null)
            return NotFound();

        var viewModel = new MedicalPrescriptionCreateViewModel
        {
            ClinicalRecordId = clinicalRecord.Id,
            PatientName = $"{clinicalRecord.Patient.LastName}, {clinicalRecord.Patient.FirstName}",
            PatientDocument = clinicalRecord.Patient.DocumentNumber,
            AppointmentDate = clinicalRecord.Appointment.AppointmentDate,
            ProfessionalName = $"{professional.ApplicationUser.FirstName} {professional.ApplicationUser.LastName}",
            ProfessionalLicenseNumber = professional.LicenseNumber,
            Items = new List<MedicalPrescriptionItemViewModel>
            {
                new()
            }
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePrescription(
        MedicalPrescriptionCreateViewModel viewModel)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var clinicalRecord = await GetClinicalRecordAsync(
            viewModel.ClinicalRecordId,
            professional.Id);

        if (clinicalRecord is null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            PopulatePrescriptionViewModel(
                viewModel,
                clinicalRecord,
                professional);

            return View(viewModel);
        }

        var document = new MedicalDocument
        {
            ClinicalRecordId = clinicalRecord.Id,
            DocumentType = MedicalDocumentType.Prescription,
            PrescriptionItems = viewModel.Items.Select(item =>
                new MedicalPrescriptionItem
                {
                    Medication = item.Medication.Trim(),
                    Presentation = item.Presentation?.Trim(),
                    Dosage = item.Dosage.Trim(),
                    Frequency = item.Frequency.Trim(),
                    Duration = item.Duration.Trim(),
                    Instructions = item.Instructions?.Trim()
                }).ToList()
        };

        try
        {
            await _medicalDocumentService.CreateAsync(
                document,
                professional.Id);

            TempData["Success"] =
                "La receta médica se generó correctamente. Ya podés descargarla o imprimirla.";

            return RedirectToAction(
                nameof(Documents),
                new { clinicalRecordId = clinicalRecord.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            PopulatePrescriptionViewModel(
                viewModel,
                clinicalRecord,
                professional);

            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> CreateCertificate(int clinicalRecordId)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var clinicalRecord = await GetClinicalRecordAsync(
            clinicalRecordId,
            professional.Id);

        if (clinicalRecord is null)
            return NotFound();

        var viewModel = new MedicalCertificateCreateViewModel
        {
            ClinicalRecordId = clinicalRecord.Id,
            PatientName = $"{clinicalRecord.Patient.LastName}, {clinicalRecord.Patient.FirstName}",
            PatientDocument = clinicalRecord.Patient.DocumentNumber,
            AppointmentDate = clinicalRecord.Appointment.AppointmentDate,
            ProfessionalName = $"{professional.ApplicationUser.FirstName} {professional.ApplicationUser.LastName}",
            ProfessionalLicenseNumber = professional.LicenseNumber
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCertificate(
        MedicalCertificateCreateViewModel viewModel)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var clinicalRecord = await GetClinicalRecordAsync(
            viewModel.ClinicalRecordId,
            professional.Id);

        if (clinicalRecord is null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            PopulateCertificateViewModel(
                viewModel,
                clinicalRecord,
                professional);

            return View(viewModel);
        }

        var document = new MedicalDocument
        {
            ClinicalRecordId = clinicalRecord.Id,
            DocumentType = MedicalDocumentType.MedicalCertificate,
            Content = viewModel.Content.Trim()
        };

        try
        {
            await _medicalDocumentService.CreateAsync(
                document,
                professional.Id);

            TempData["Success"] =
                "La constancia médica se generó correctamente. Ya podés descargarla o imprimirla.";

            return RedirectToAction(
                nameof(Documents),
                new { clinicalRecordId = clinicalRecord.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            PopulateCertificateViewModel(
                viewModel,
                clinicalRecord,
                professional);

            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Documents(int clinicalRecordId)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var clinicalRecord = await GetClinicalRecordAsync(
            clinicalRecordId,
            professional.Id);

        if (clinicalRecord is null)
            return NotFound();

        var documents = await _medicalDocumentService.GetByClinicalRecordAsync(
            clinicalRecordId,
            professional.Id);

        ViewBag.ClinicalRecordId = clinicalRecordId;
        ViewBag.PatientName =
            $"{clinicalRecord.Patient.LastName}, {clinicalRecord.Patient.FirstName}";

        return View(documents);
    }

    [HttpGet]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var professional = await GetCurrentProfessionalAsync();

        if (professional is null)
            return Forbid();

        var document = await _medicalDocumentService.GetByIdAsync(
            id,
            professional.Id);

        if (document is null)
            return NotFound();

        var patient = document.ClinicalRecord.Patient;

        byte[] pdf;

        if (document.DocumentType == MedicalDocumentType.Prescription)
        {
            pdf = GeneratePrescriptionPdf(document, professional);
        }
        else if (document.DocumentType == MedicalDocumentType.MedicalCertificate)
        {
            pdf = GenerateCertificatePdf(document, professional);
        }
        else
        {
            return BadRequest("El tipo de documento no es válido.");
        }

        var fileName = document.DocumentType ==
                       MedicalDocumentType.Prescription
            ? $"Receta_{patient.DocumentNumber}_{document.Id}.pdf"
            : $"Constancia_{patient.DocumentNumber}_{document.Id}.pdf";

        return File(pdf, "application/pdf", fileName);
    }

    private async Task<ClinicalRecord?> GetClinicalRecordAsync(
        int clinicalRecordId,
        int professionalId)
    {
        if (clinicalRecordId <= 0)
            return null;

        return await _context.ClinicalRecords
            .AsNoTracking()
            .Include(cr => cr.Patient)
            .Include(cr => cr.Professional)
                .ThenInclude(p => p.ApplicationUser)
            .Include(cr => cr.Appointment)
            .FirstOrDefaultAsync(cr =>
                cr.Id == clinicalRecordId &&
                cr.ProfessionalId == professionalId);
    }

    private async Task<Professional?> GetCurrentProfessionalAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return null;

        return await _professionalService
            .GetByApplicationUserIdAsync(userId);
    }

    private void PopulatePrescriptionViewModel(
        MedicalPrescriptionCreateViewModel viewModel,
        ClinicalRecord clinicalRecord,
        Professional professional)
    {
        viewModel.PatientName =
            $"{clinicalRecord.Patient.LastName}, {clinicalRecord.Patient.FirstName}";

        viewModel.PatientDocument =
            clinicalRecord.Patient.DocumentNumber;

        viewModel.AppointmentDate =
            clinicalRecord.Appointment.AppointmentDate;

        viewModel.ProfessionalName =
            $"{professional.ApplicationUser.FirstName} {professional.ApplicationUser.LastName}";

        viewModel.ProfessionalLicenseNumber =
            professional.LicenseNumber;
    }

    private void PopulateCertificateViewModel(
        MedicalCertificateCreateViewModel viewModel,
        ClinicalRecord clinicalRecord,
        Professional professional)
    {
        viewModel.PatientName =
            $"{clinicalRecord.Patient.LastName}, {clinicalRecord.Patient.FirstName}";

        viewModel.PatientDocument =
            clinicalRecord.Patient.DocumentNumber;

        viewModel.AppointmentDate =
            clinicalRecord.Appointment.AppointmentDate;

        viewModel.ProfessionalName =
            $"{professional.ApplicationUser.FirstName} {professional.ApplicationUser.LastName}";

        viewModel.ProfessionalLicenseNumber =
            professional.LicenseNumber;
    }

    private byte[] GeneratePrescriptionPdf(
        MedicalDocument document,
        Professional professional)
    {
        var patient = document.ClinicalRecord.Patient;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header()
                    .Column(column =>
                    {
                        column.Item().Text("MEDIGEST")
                            .FontSize(22)
                            .Bold();

                        column.Item().Text("RECETA MÉDICA")
                            .FontSize(16)
                            .Bold();

                        column.Item().PaddingTop(8)
                            .LineHorizontal(1);
                    });

                page.Content()
                    .PaddingVertical(20)
                    .Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text(
                            $"Paciente: {patient.LastName}, {patient.FirstName}");

                        column.Item().Text(
                            $"DNI: {patient.DocumentNumber}");

                        column.Item().Text(
                            $"Fecha de atención: {document.ClinicalRecord.Appointment.AppointmentDate:dd/MM/yyyy}");

                        column.Item().PaddingTop(15)
                            .Text("Medicamentos indicados")
                            .Bold()
                            .FontSize(13);

                        foreach (var item in document.PrescriptionItems)
                        {
                            column.Item().BorderBottom(1)
                                .PaddingVertical(8)
                                .Column(medicine =>
                                {
                                    medicine.Item().Text(item.Medication)
                                        .Bold();

                                    if (!string.IsNullOrWhiteSpace(item.Presentation))
                                        medicine.Item().Text($"Presentación: {item.Presentation}");

                                    medicine.Item().Text($"Dosis: {item.Dosage}");
                                    medicine.Item().Text($"Frecuencia: {item.Frequency}");
                                    medicine.Item().Text($"Duración: {item.Duration}");

                                    if (!string.IsNullOrWhiteSpace(item.Instructions))
                                        medicine.Item().Text($"Indicaciones: {item.Instructions}");
                                });
                        }
                    });

                page.Footer()
                    .Column(column =>
                    {
                        column.Item().LineHorizontal(1);

                        column.Item().PaddingTop(10)
                            .AlignRight()
                            .Text($"{professional.ApplicationUser.FirstName} {professional.ApplicationUser.LastName}")
                            .Bold();

                        column.Item().AlignRight()
                            .Text($"Matrícula: {professional.LicenseNumber}");
                    });
            });
        }).GeneratePdf();
    }

    private byte[] GenerateCertificatePdf(
        MedicalDocument document,
        Professional professional)
    {
        var patient = document.ClinicalRecord.Patient;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Column(column =>
                    {
                        column.Item().Text("MEDIGEST")
                            .FontSize(22)
                            .Bold();

                        column.Item().Text("CONSTANCIA MÉDICA")
                            .FontSize(16)
                            .Bold();

                        column.Item().PaddingTop(8)
                            .LineHorizontal(1);
                    });

                page.Content()
                    .PaddingVertical(30)
                    .Column(column =>
                    {
                        column.Spacing(15);

                        column.Item().Text(
                            $"Se deja constancia de que {patient.FirstName} {patient.LastName}, DNI {patient.DocumentNumber}:");

                        column.Item().PaddingTop(15)
                            .Text(document.Content ?? string.Empty);

                        column.Item().PaddingTop(30)
                            .Text(
                                $"Fecha: {document.ClinicalRecord.Appointment.AppointmentDate:dd/MM/yyyy}");
                    });

                page.Footer()
                    .Column(column =>
                    {
                        column.Item().LineHorizontal(1);

                        column.Item().PaddingTop(10)
                            .AlignRight()
                            .Text($"{professional.ApplicationUser.FirstName} {professional.ApplicationUser.LastName}")
                            .Bold();

                        column.Item().AlignRight()
                            .Text($"Matrícula: {professional.LicenseNumber}");
                    });
            });
        }).GeneratePdf();
    }
}
