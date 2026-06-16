using DentalManager.Application.Common.Interfaces;
using DentalManager.Infrastructure.Data;
using DentalManager.Infrastructure.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DentalManager.Infrastructure.Services;

public class PdfService : IPdfService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileService _fileService;
    private readonly ILogger<PdfService> _logger;

    public PdfService(
        ApplicationDbContext context,
        IFileService fileService,
        ILogger<PdfService> logger)
    {
        _context = context;
        _fileService = fileService;
        _logger = logger;

        // Configure QuestPDF licence (Community for open-source)
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> GenerateInvoicePdfAsync(Guid invoiceId, CancellationToken ct = default)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Patient)
            .Include(i => i.Lines)
            .ThenInclude(l => l.StockItem)
            .Include(i => i.Lines)
            .ThenInclude(l => l.Act)
            .FirstOrDefaultAsync(i => i.Id == invoiceId, ct)
            ?? throw new ArgumentException($"Invoice {invoiceId} not found.", nameof(invoiceId));

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(c => ComposeHeader(c, "FACTURE", invoice.InvoiceNumber));
                page.Content().Element(c => ComposeInvoiceContent(c, invoice));
                page.Footer().Element(ComposeFooter);
            });
        });

        var pdfBytes = document.GeneratePdf();
        _logger.LogInformation("Invoice PDF generated: {InvoiceId}", invoiceId);
        return pdfBytes;
    }

    public async Task<byte[]> GenerateReceiptPdfAsync(Guid paymentId, CancellationToken ct = default)
    {
        var payment = await _context.Payments
            .Include(p => p.Invoice)
            .ThenInclude(i => i.Patient)
            .FirstOrDefaultAsync(p => p.Id == paymentId, ct)
            ?? throw new ArgumentException($"Payment {paymentId} not found.", nameof(paymentId));

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(c => ComposeHeader(c, "REÇU DE PAIEMENT", payment.PaymentNumber));
                page.Content().Element(c => ComposeReceiptContent(c, payment));
                page.Footer().Element(ComposeFooter);
            });
        });

        var pdfBytes = document.GeneratePdf();
        _logger.LogInformation("Receipt PDF generated: {PaymentId}", paymentId);
        return pdfBytes;
    }

    public async Task<byte[]> GeneratePurchaseOrderPdfAsync(Guid purchaseOrderId, CancellationToken ct = default)
    {
        var order = await _context.PurchaseOrders
            .Include(o => o.Supplier)
            .Include(o => o.Lines)
            .ThenInclude(l => l.StockItem)
            .FirstOrDefaultAsync(o => o.Id == purchaseOrderId, ct)
            ?? throw new ArgumentException($"PurchaseOrder {purchaseOrderId} not found.", nameof(purchaseOrderId));

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(c => ComposeHeader(c, "BON DE COMMANDE", order.OrderNumber));
                page.Content().Element(c => ComposePurchaseOrderContent(c, order));
                page.Footer().Element(ComposeFooter);
            });
        });

        var pdfBytes = document.GeneratePdf();
        _logger.LogInformation("PurchaseOrder PDF generated: {PurchaseOrderId}", purchaseOrderId);
        return pdfBytes;
    }

    private void ComposeHeader(IContainer container, string title, string number)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text("DentalManager").Bold().FontSize(18).FontColor(Colors.Blue.Darken2);
                col.Item().Text("Cabinet Dentaire").FontSize(9).FontColor(Colors.Grey.Medium);
            });

            row.ConstantItem(150).AlignRight().Column(col =>
            {
                col.Item().Text(title).Bold().FontSize(16);
                col.Item().Text($"N° {number}").FontSize(11);
                col.Item().Text($"Date: {DateTime.Now:dd/MM/yyyy}").FontSize(9);
            });
        });

        container.PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
    }

    private void ComposeInvoiceContent(IContainer container, Domain.Entities.Invoice invoice)
    {
        container.PaddingTop(15).Column(col =>
        {
            // Patient info
            col.Item().Row(row =>
            {
                row.RelativeItem().Text($"Patient: {invoice.Patient.FullName}").Bold();
                row.RelativeItem().AlignRight().Text($"Date: {invoice.Date:dd/MM/yyyy}");
            });

            col.Item().PaddingVertical(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

            // Lines table
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(3);
                    cols.ConstantColumn(50);
                    cols.ConstantColumn(80);
                    cols.ConstantColumn(80);
                    cols.ConstantColumn(80);
                });

                table.Header(header =>
                {
                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Description").Bold();
                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).AlignRight().Text("Qté").Bold();
                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).AlignRight().Text("Prix Unit.").Bold();
                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).AlignRight().Text("TVA").Bold();
                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).AlignRight().Text("Total").Bold();
                });

                foreach (var line in invoice.Lines)
                {
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(line.Description);
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{line.Quantity:N2}");
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{line.UnitPrice:N2} €");
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{line.VatRate:P0}");
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text($"{line.TotalWithVat:N2} €");
                }
            });

            // Totals
            col.Item().PaddingTop(10).AlignRight().Column(totals =>
            {
                totals.Item().Text($"Sous-total: {invoice.SubTotal:N2} €");
                if (invoice.DiscountAmount > 0)
                    totals.Item().Text($"Remise ({invoice.DiscountPercent}%): -{invoice.DiscountAmount:N2} €");
                totals.Item().Text($"TVA: {invoice.TaxAmount:N2} €");
                totals.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                totals.Item().PaddingTop(5).Text($"TOTAL: {invoice.Total:N2} €").Bold().FontSize(14);
                totals.Item().Text($"Payé: {invoice.AmountPaid:N2} €").FontColor(Colors.Green.Darken2);
                totals.Item().Text($"Reste à payer: {invoice.BalanceDue:N2} €").FontColor(Colors.Red.Darken2);
            });

            if (!string.IsNullOrWhiteSpace(invoice.Notes))
                col.Item().PaddingTop(15).Text($"Notes: {invoice.Notes}").FontSize(9).Italic();
        });
    }

    private void ComposeReceiptContent(IContainer container, Domain.Entities.Payment payment)
    {
        container.PaddingTop(10).Column(col =>
        {
            col.Item().Text($"Reçu pour: {payment.Invoice.Patient.FullName}").Bold();
            col.Item().Text($"Facture N°: {payment.Invoice.InvoiceNumber}");
            col.Item().Text($"Date du paiement: {payment.Date:dd/MM/yyyy}");
            col.Item().PaddingTop(10).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
            col.Item().PaddingTop(10).Text($"Montant payé: {payment.Amount:N2} €").FontSize(14).Bold().FontColor(Colors.Green.Darken2);
            col.Item().Text($"Méthode: {payment.PaymentMethod}");
            if (!string.IsNullOrWhiteSpace(payment.Reference))
                col.Item().Text($"Référence: {payment.Reference}");
        });
    }

    private void ComposePurchaseOrderContent(IContainer container, Domain.Entities.PurchaseOrder order)
    {
        container.PaddingTop(15).Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Fournisseur:").Bold();
                    c.Item().Text(order.Supplier.Name);
                    if (!string.IsNullOrWhiteSpace(order.Supplier.ContactPerson))
                        c.Item().Text($"Contact: {order.Supplier.ContactPerson}");
                    if (!string.IsNullOrWhiteSpace(order.Supplier.Phone))
                        c.Item().Text(order.Supplier.Phone);
                });
                row.RelativeItem().AlignRight().Column(c =>
                {
                    c.Item().Text($"Date: {order.Date:dd/MM/yyyy}");
                    c.Item().Text($"Livraison prévue: {order.ExpectedDeliveryDate:dd/MM/yyyy}");
                    c.Item().Text($"Statut: {order.Status}");
                });
            });

            col.Item().PaddingVertical(10).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(3);
                    cols.ConstantColumn(60);
                    cols.ConstantColumn(80);
                    cols.ConstantColumn(80);
                });

                table.Header(header =>
                {
                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Article").Bold();
                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).AlignRight().Text("Qté").Bold();
                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).AlignRight().Text("Prix Unit.").Bold();
                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).AlignRight().Text("Total").Bold();
                });

                foreach (var line in order.Lines)
                {
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                        .Text(line.StockItem?.Name ?? "—");
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                        .Text($"{line.Quantity:N2}");
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                        .Text($"{line.UnitPrice:N2} €");
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                        .Text($"{line.TotalPrice:N2} €");
                }
            });

            col.Item().PaddingTop(10).AlignRight().Column(totals =>
            {
                totals.Item().Text($"Sous-total: {order.SubTotal:N2} €");
                totals.Item().Text($"TVA: {order.TaxAmount:N2} €");
                totals.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                totals.Item().PaddingTop(5).Text($"TOTAL: {order.Total:N2} €").Bold().FontSize(14);
            });

            if (!string.IsNullOrWhiteSpace(order.Notes))
                col.Item().PaddingTop(15).Text($"Notes: {order.Notes}").FontSize(9).Italic();
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.AlignCenter().Text(text =>
        {
            text.Span("Page ");
            text.CurrentPageNumber();
            text.Span(" / ");
            text.TotalPages();
        });
    }
}
