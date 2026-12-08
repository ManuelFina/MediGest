
using MediGest.Web.Exceptions;
using MediGest.Web.Models.Entities;
using MediGest.Web.Models.Enums;
using MediGest.Web.Services.Interfaces;
using MediGest.Web.ViewModels.Invoices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Security.Claims;
using System.Globalization;

namespace MediGest.Web.Areas.Reception.Controllers;

[Area("Reception")]
[Authorize(Roles = "Receptionist")]
public class InvoicesController : Controller
{
    private readonly IInvoiceService _invoiceService;
    private readonly IPaymentService _paymentService;
    private readonly IPatientService _patientService;
    private readonly IPatientAffiliationService _affiliationService;
    private readonly IAppointmentService _appointmentService;
    private readonly IMedicalService _medicalService;

    public InvoicesController(
        IInvoiceService invoiceService,
        IPaymentService paymentService,
        IPatientService patientService,
        IPatientAffiliationService affiliationService,
        IAppointmentService appointmentService,
        IMedicalService medicalService)
    {
        _invoiceService = invoiceService;
        _paymentService = paymentService;
        _patientService = patientService;
        _affiliationService = affiliationService;
        _appointmentService = appointmentService;
        _medicalService = medicalService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var invoices = (await _invoiceService.GetAllAsync()).ToList();

        var viewModel = new InvoiceListViewModel
        {
            Invoices = invoices.Select(i =>
            {
                var paidAmount = i.Payments.Sum(p => p.Amount);

                return new InvoiceListItemViewModel
                {
                    Id = i.Id,
                    Number = i.Number,
                    PatientName = $"{i.Patient.LastName}, {i.Patient.FirstName}",
                    HealthPlanName = i.PatientAffiliation?.HealthPlan.Name,
                    IssueDate = i.IssueDate,
                    Total = i.Total,
                    CoverageAmount = i.CoverageAmount,
                    PatientAmount = i.PatientAmount,
                    PaidAmount = paidAmount,
                    PendingAmount = Math.Max(0, i.PatientAmount - paidAmount),
                    Status = i.Status
                };
            }).ToList(),

            TotalInvoices = invoices.Count,

            PendingInvoices = invoices.Count(i =>
                i.Status == InvoiceStatus.Pending),

            PartiallyPaidInvoices = invoices.Count(i =>
                i.Status == InvoiceStatus.PartiallyPaid),

            PaidInvoices = invoices.Count(i =>
                i.Status == InvoiceStatus.Paid),

            TotalBilled = invoices
                .Where(i => i.Status != InvoiceStatus.Cancelled)
                .Sum(i => i.Total),

            TotalPending = invoices
                .Where(i => i.Status != InvoiceStatus.Cancelled)
                .Sum(i => Math.Max(
                    0,
                    i.PatientAmount - i.Payments.Sum(p => p.Amount)))
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? patientId)
    {
        var viewModel = new InvoiceFormViewModel
        {
            PatientId = patientId ?? 0,
            Details = new List<InvoiceDetailFormViewModel>
            {
                new()
            }
        };

        await LoadInvoiceFormDataAsync(viewModel, patientId);

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvoiceFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await LoadInvoiceFormDataAsync(viewModel, viewModel.PatientId);
            return View(viewModel);
        }

        var invoice = new Invoice
        {
            PatientId = viewModel.PatientId,
            PatientAffiliationId = viewModel.PatientAffiliationId,
            IssueDate = viewModel.IssueDate,
            Notes = viewModel.Notes,

            Details = viewModel.Details.Select(d => new InvoiceDetail
            {
                MedicalServiceId = d.MedicalServiceId,
                AppointmentId = d.AppointmentId,
                ServiceDate = d.ServiceDate,
                Quantity = d.Quantity,
                AuthorizationNumber = d.AuthorizationNumber
            }).ToList()
        };

        try
        {
            var createdInvoice = await _invoiceService.CreateAsync(invoice);

            TempData["Success"] =
                $"La factura {createdInvoice.Number} fue emitida correctamente. Ahora registrá el cobro.";

            return RedirectToAction(
                nameof(RegisterPayment),
                new { invoiceId = createdInvoice.Id });
        }
        catch (BusinessException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);

            await LoadInvoiceFormDataAsync(viewModel, viewModel.PatientId);

            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var invoice = await _invoiceService.GetByIdAsync(id);

        if (invoice is null)
        {
            return NotFound();
        }

        var paidAmount = invoice.Payments.Sum(p => p.Amount);

        var viewModel = new InvoiceDetailsViewModel
        {
            Id = invoice.Id,
            Number = invoice.Number,
            PatientId = invoice.PatientId,

            PatientName =
                $"{invoice.Patient.LastName}, {invoice.Patient.FirstName}",

            PatientDocumentNumber = invoice.Patient.DocumentNumber,
            PatientPhoneNumber = invoice.Patient.PhoneNumber,

            HealthInsuranceName =
                invoice.PatientAffiliation?.HealthInsurance.Name,

            HealthPlanName =
                invoice.PatientAffiliation?.HealthPlan.Name,

            MembershipNumber =
                invoice.PatientAffiliation?.MembershipNumber,

            IssueDate = invoice.IssueDate,
            Notes = invoice.Notes,
            Subtotal = invoice.Subtotal,
            CoverageAmount = invoice.CoverageAmount,
            PatientAmount = invoice.PatientAmount,
            Total = invoice.Total,
            PaidAmount = paidAmount,

            PendingAmount = Math.Max(
                0,
                invoice.PatientAmount - paidAmount),

            Status = invoice.Status,

            Details = invoice.Details.Select(d =>
                new InvoiceDetailItemViewModel
                {
                    Description = d.Description,
                    ServiceDate = d.ServiceDate,
                    AuthorizationNumber = d.AuthorizationNumber,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    UnitCoverageAmount = d.UnitCoverageAmount,
                    Subtotal = d.Subtotal,
                    CoverageAmount = d.CoverageAmount,
                    PatientAmount = d.PatientAmount,
                    AppointmentId = d.AppointmentId
                }).ToList(),

            Payments = invoice.Payments.Select(p =>
                new InvoicePaymentItemViewModel
                {
                    Id = p.Id,
                    PaymentDate = p.PaymentDate,
                    Amount = p.Amount,
                    Method = p.Method,
                    Reference = p.Reference,
                    Notes = p.Notes
                }).ToList()
        };

        return View(viewModel);
    }

    // DESCARGA DE FACTURA PDF

    [HttpGet]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var invoice = await _invoiceService.GetByIdAsync(id);

        if (invoice is null)
        {
            return NotFound();
        }

        var culture = new CultureInfo("es-AR");

        var paidAmount = invoice.Payments.Sum(p => p.Amount);

        var pendingAmount = Math.Max(
            0,
            invoice.PatientAmount - paidAmount);

        var statusLabel = invoice.Status switch
        {
            InvoiceStatus.Pending => "Pendiente",
            InvoiceStatus.PartiallyPaid => "Pago parcial",
            InvoiceStatus.Paid => "Pagada",
            InvoiceStatus.Cancelled => "Anulada",
            _ => "Desconocido"
        };

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(35);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(column =>
                {
                    column.Item()
                        .Text("MediGest")
                        .FontSize(24)
                        .Bold()
                        .FontColor(Colors.Blue.Medium);

                    column.Item()
                        .Text("Sistema de gestión médica")
                        .FontSize(10)
                        .FontColor(Colors.Grey.Medium);

                    column.Item()
                        .PaddingTop(10)
                        .LineHorizontal(1)
                        .LineColor(Colors.Grey.Lighten2);
                });

                page.Content()
                    .PaddingVertical(20)
                    .Column(column =>
                    {
                        column.Spacing(12);

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(info =>
                            {
                                info.Item()
                                    .Text("COMPROBANTE")
                                    .FontSize(10)
                                    .Bold();

                                info.Item()
                                    .Text(invoice.Number)
                                    .FontSize(18)
                                    .Bold();

                                info.Item()
                                    .Text($"Estado: {statusLabel}");
                            });

                            row.ConstantItem(150)
                                .AlignRight()
                                .Column(info =>
                                {
                                    info.Item()
                                        .Text("Fecha de emisión")
                                        .FontColor(Colors.Grey.Medium);

                                    info.Item().Text(
                                        invoice.IssueDate.ToString("dd/MM/yyyy"));
                                });
                        });

                        column.Item()
                            .PaddingTop(5)
                            .LineHorizontal(1);

                        // DATOS DEL PACIENTE

                        column.Item()
                            .Text("DATOS DEL PACIENTE")
                            .Bold()
                            .FontSize(11);

                        column.Item().Text(
                            $"Nombre: {invoice.Patient.LastName}, {invoice.Patient.FirstName}");

                        column.Item().Text(
                            $"Documento: {invoice.Patient.DocumentNumber}");

                        column.Item().Text(
                            $"Teléfono: {invoice.Patient.PhoneNumber ?? "No informado"}");

                        // COBERTURA MÉDICA

                        column.Item()
                            .PaddingTop(5)
                            .Text("COBERTURA MÉDICA")
                            .Bold()
                            .FontSize(11);

                        if (invoice.PatientAffiliation is not null)
                        {
                            column.Item().Text(
                                $"Obra social: {invoice.PatientAffiliation.HealthInsurance.Name}");

                            column.Item().Text(
                                $"Plan: {invoice.PatientAffiliation.HealthPlan.Name}");

                            column.Item().Text(
                                $"Número de afiliado: {invoice.PatientAffiliation.MembershipNumber}");
                        }
                        else
                        {
                            column.Item().Text("Atención particular");
                        }

                        // PRESTACIONES

                        column.Item()
                            .PaddingTop(10)
                            .Text("PRESTACIONES FACTURADAS")
                            .Bold()
                            .FontSize(11);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(1.5f);
                            });

                            table.Header(header =>
                            {
                                header.Cell()
                                    .Element(HeaderCell)
                                    .Text("Prestación");

                                header.Cell()
                                    .Element(HeaderCell)
                                    .AlignRight()
                                    .Text("Cant.");

                                header.Cell()
                                    .Element(HeaderCell)
                                    .AlignRight()
                                    .Text("Precio");

                                header.Cell()
                                    .Element(HeaderCell)
                                    .AlignRight()
                                    .Text("Subtotal");
                            });

                            foreach (var detail in invoice.Details)
                            {
                                table.Cell()
                                    .Element(BodyCell)
                                    .Text(detail.Description);

                                table.Cell()
                                    .Element(BodyCell)
                                    .AlignRight()
                                    .Text(detail.Quantity.ToString());

                                table.Cell()
                                    .Element(BodyCell)
                                    .AlignRight()
                                    .Text(detail.UnitPrice.ToString("C2", culture));

                                table.Cell()
                                    .Element(BodyCell)
                                    .AlignRight()
                                    .Text(detail.Subtotal.ToString("C2", culture));
                            }
                        });

                        // RESUMEN DE IMPORTES

                        column.Item()
                            .PaddingTop(10)
                            .Text("RESUMEN DE IMPORTES")
                            .Bold()
                            .FontSize(11);

                        AddAmountRow(
                            column, "Subtotal", invoice.Subtotal, culture);

                        AddAmountRow(
                            column, "Cobertura médica",
                            -invoice.CoverageAmount, culture);

                        AddAmountRow(
                            column, "A cargo del paciente",
                            invoice.PatientAmount, culture);

                        AddAmountRow(
                            column, "Total abonado",
                            paidAmount, culture);

                        AddAmountRow(
                            column, "Saldo pendiente",
                            pendingAmount, culture);

                        // HISTORIAL DE PAGOS

                        column.Item()
                            .PaddingTop(10)
                            .Text("HISTORIAL DE PAGOS")
                            .Bold()
                            .FontSize(11);

                        if (invoice.Payments.Any())
                        {
                            foreach (var payment in invoice.Payments
                                .OrderByDescending(p => p.PaymentDate))
                            {
                                var method = payment.Method switch
                                {
                                    PaymentMethod.Cash => "Efectivo",
                                    PaymentMethod.DebitCard => "Tarjeta de débito",
                                    PaymentMethod.CreditCard => "Tarjeta de crédito",
                                    PaymentMethod.BankTransfer => "Transferencia",
                                    PaymentMethod.Other => "Otro",
                                    _ => "Desconocido"
                                };

                                column.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(
                                        $"{payment.PaymentDate:dd/MM/yyyy} - {method}");

                                    row.ConstantItem(110)
                                        .AlignRight()
                                        .Text(payment.Amount.ToString("C2", culture));
                                });
                            }
                        }
                        else
                        {
                            column.Item()
                                .Text("Todavía no se registraron pagos.")
                                .FontColor(Colors.Grey.Medium);
                        }

                        // OBSERVACIONES

                        if (!string.IsNullOrWhiteSpace(invoice.Notes))
                        {
                            column.Item()
                                .PaddingTop(10)
                                .Text("OBSERVACIONES")
                                .Bold()
                                .FontSize(11);

                            column.Item().Text(invoice.Notes);
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span(
                            "MediGest - Comprobante interno de prestaciones médicas")
                            .FontSize(8)
                            .FontColor(Colors.Grey.Medium);
                    });
            });
        });

        var pdfBytes = document.GeneratePdf();

        var fileName = $"Factura-{invoice.Number}.pdf";

        return File(
            pdfBytes,
            "application/pdf",
            fileName);
    }

    [HttpGet]
    public async Task<IActionResult> RegisterPayment(int invoiceId)
    {
        var invoice = await _invoiceService.GetByIdAsync(invoiceId);

        if (invoice is null)
        {
            return NotFound();
        }

        var paidAmount = invoice.Payments.Sum(p => p.Amount);

        var pendingAmount = invoice.PatientAmount - paidAmount;

        if (invoice.Status == InvoiceStatus.Cancelled ||
            invoice.Status == InvoiceStatus.Paid ||
            pendingAmount <= 0)
        {
            TempData["Error"] =
                "La factura no admite nuevos pagos.";

            return RedirectToAction(
                nameof(Details),
                new { id = invoiceId });
        }

        var viewModel = new PaymentFormViewModel
        {
            InvoiceId = invoice.Id,
            PaymentDate = DateTime.Today,

            InvoiceNumber = invoice.Number,

            PatientName =
                $"{invoice.Patient.LastName}, {invoice.Patient.FirstName}",

            InvoiceAmount = invoice.PatientAmount,
            PaidAmount = paidAmount,
            PendingAmount = pendingAmount
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterPayment(
        PaymentFormViewModel viewModel)
    {
        var invoice = await _invoiceService.GetByIdAsync(
            viewModel.InvoiceId);

        if (invoice is null)
        {
            return NotFound();
        }

        if (invoice.Status == InvoiceStatus.Cancelled ||
            invoice.Status == InvoiceStatus.Paid)
        {
            TempData["Error"] =
                "La factura no admite nuevos pagos.";

            return RedirectToAction(
                nameof(Details),
                new { id = invoice.Id });
        }

        if (!ModelState.IsValid)
        {
            await LoadPaymentFormDataAsync(viewModel);
            return View(viewModel);
        }

        var paidAmount = invoice.Payments.Sum(p => p.Amount);
        var pendingAmount = invoice.PatientAmount - paidAmount;

        if (pendingAmount <= 0)
        {
            TempData["Error"] =
                "La factura no tiene saldo pendiente.";

            return RedirectToAction(
                nameof(Details),
                new { id = invoice.Id });
        }

        var userId = User.FindFirstValue(
            System.Security.Claims.ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Forbid();
        }

        var payment = new Payment
        {
            InvoiceId = invoice.Id,
            PaymentDate = viewModel.PaymentDate,
            Amount = pendingAmount,
            Method = viewModel.Method,
            Reference = viewModel.Reference,
            Notes = viewModel.Notes
        };

        try
        {
            await _paymentService.RegisterAsync(payment, userId);

            TempData["Success"] =
                "Pago registrado correctamente. La factura está pagada y, si corresponde, el turno quedó confirmado.";

            return RedirectToAction(
                nameof(Details),
                new { id = invoice.Id });
        }
        catch (BusinessException exception)
        {
            ModelState.AddModelError(
                string.Empty,
                exception.Message);

            await LoadPaymentFormDataAsync(viewModel);

            return View(viewModel);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            await _invoiceService.CancelAsync(id);

            TempData["Success"] =
                "La factura fue anulada correctamente.";
        }
        catch (BusinessException exception)
        {
            TempData["Error"] = exception.Message;
        }

        return RedirectToAction(
            nameof(Details),
            new { id });
    }

    private async Task LoadInvoiceFormDataAsync(
        InvoiceFormViewModel viewModel,
        int? patientId)
    {
        var patients = await _patientService.GetAllAsync();

        viewModel.Patients = patients
            .Where(p => p.IsActive)
            .Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.LastName}, {p.FirstName} - {p.DocumentNumber}"
            })
            .ToList();

        var medicalServices = await _medicalService.GetActiveAsync();

        viewModel.MedicalServices = medicalServices
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            })
            .ToList();

        viewModel.Affiliations = new List<SelectListItem>();

        var appointments = new List<SelectListItem>();

        if (patientId.HasValue && patientId.Value > 0)
        {
            var affiliations =
                await _affiliationService.GetCurrentByPatientIdAsync(
                    patientId.Value);

            viewModel.Affiliations = affiliations.Select(a =>
                new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = a.MembershipNumber
                }).ToList();

            var patientAppointments =
                await _appointmentService.GetByPatientAsync(
                    patientId.Value);

            appointments = patientAppointments
                .Where(a => a.Status == AppointmentStatus.Completed)
                .Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = $"{a.AppointmentDate:dd/MM/yyyy} - {a.StartTime:HH\\:mm}"
                })
                .ToList();
        }

        foreach (var detail in viewModel.Details)
        {
            detail.Appointments = appointments;
        }
    }

    private async Task LoadPaymentFormDataAsync(
        PaymentFormViewModel viewModel)
    {
        var invoice = await _invoiceService.GetByIdAsync(
            viewModel.InvoiceId);

        if (invoice is null)
        {
            return;
        }

        var paidAmount = invoice.Payments.Sum(p => p.Amount);

        viewModel.InvoiceNumber = invoice.Number;

        viewModel.PatientName =
            $"{invoice.Patient.LastName}, {invoice.Patient.FirstName}";

        viewModel.InvoiceAmount = invoice.PatientAmount;
        viewModel.PaidAmount = paidAmount;

        viewModel.PendingAmount = Math.Max(
            0,
            invoice.PatientAmount - paidAmount);
    }

    // HELPERS PARA EL PDF

    private static IContainer HeaderCell(IContainer container)
    {
        return container
            .Background(Colors.Blue.Lighten4)
            .Padding(5)
            .DefaultTextStyle(x => x.Bold());
    }

    private static IContainer BodyCell(IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(5);
    }

    private static void AddAmountRow(
        ColumnDescriptor column,
        string label,
        decimal amount,
        CultureInfo culture)
    {
        column.Item().Row(row =>
        {
            row.RelativeItem().Text(label);

            row.ConstantItem(130)
                .AlignRight()
                .Text(amount.ToString("C2", culture));
        });
    }
}
