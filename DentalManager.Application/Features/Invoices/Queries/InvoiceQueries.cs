using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Invoices.DTOs;
using DentalManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Invoices.Queries;

public static class InvoiceQueries
{
    // ===== Get By Id =====
    public class GetInvoiceByIdHandler : IRequestHandler<GetInvoiceByIdQuery, Result<InvoiceDetailDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetInvoiceByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<InvoiceDetailDto>> Handle(GetInvoiceByIdQuery request, CancellationToken ct)
        {
            var invoice = await _context.Invoices
                .Include(x => x.Patient)
                .Include(x => x.Consultation)
                .Include(x => x.Lines).ThenInclude(l => l.StockItem)
                .Include(x => x.Lines).ThenInclude(l => l.Act)
                .Include(x => x.Payments)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (invoice == null)
                return Result<InvoiceDetailDto>.Failure("Facture introuvable");

            var lines = invoice.Lines.Select(l => new InvoiceLineDto(
                l.Id,
                l.StockItemId,
                l.StockItem?.Code,
                l.StockItem?.Name,
                l.Act?.Code,
                l.Act?.Name,
                l.Description,
                l.Quantity,
                l.UnitPrice,
                l.VatRate,
                l.Total,
                l.TotalWithVat
            )).ToList();

            var payments = invoice.Payments.Where(p => !p.IsDeleted).Select(p => new PaymentDto(
                p.Id,
                p.PaymentNumber,
                p.Date,
                p.Amount,
                p.PaymentMethod.ToString(),
                p.Reference,
                p.Notes,
                p.CreatedAt
            )).ToList();

            var now = DateTime.Now;
            var dto = new InvoiceDetailDto(
                invoice.Id,
                invoice.InvoiceNumber,
                invoice.PatientId,
                invoice.Patient?.FullName ?? "",
                invoice.Patient?.PatientNumber ?? "",
                invoice.Patient?.Phone,
                invoice.ConsultationId,
                invoice.Consultation?.ConsultationNumber,
                invoice.Date,
                invoice.DueDate,
                invoice.Status.ToString(),
                invoice.SubTotal,
                invoice.DiscountPercent,
                invoice.DiscountAmount,
                invoice.TaxAmount,
                invoice.Total,
                invoice.AmountPaid,
                invoice.BalanceDue,
                invoice.Notes,
                lines,
                payments,
                invoice.Status != InvoiceStatus.Paid && invoice.DueDate < now,
                invoice.CreatedAt
            );

            return Result<InvoiceDetailDto>.Success(dto);
        }
    }

    // ===== Get With Pagination =====
    public class GetInvoicesWithPaginationHandler : IRequestHandler<GetInvoicesWithPaginationQuery, PagedResult<InvoiceDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetInvoicesWithPaginationHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<InvoiceDto>> Handle(GetInvoicesWithPaginationQuery request, CancellationToken ct)
        {
            var query = _context.Invoices
                .Include(x => x.Patient)
                .Where(x => !x.IsDeleted && x.Status != InvoiceStatus.Cancelled)
                .AsQueryable();

            // Filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(x =>
                    x.InvoiceNumber.ToLower().Contains(search) ||
                    x.Patient.FullName.ToLower().Contains(search));
            }

            if (request.PatientId.HasValue)
                query = query.Where(x => x.PatientId == request.PatientId);

            if (!string.IsNullOrWhiteSpace(request.Status))
                query = query.Where(x => x.Status.ToString() == request.Status);

            if (request.FromDate.HasValue)
                query = query.Where(x => x.Date >= request.FromDate);

            if (request.ToDate.HasValue)
                query = query.Where(x => x.Date <= request.ToDate);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(x => x.Date)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var now = DateTime.Now;
            var dtos = items.Select(x => new InvoiceDto(
                x.Id,
                x.InvoiceNumber,
                x.PatientId,
                x.Patient?.FullName ?? "",
                x.ConsultationId,
                x.Date,
                x.DueDate,
                x.Status.ToString(),
                x.SubTotal,
                x.DiscountAmount,
                x.TaxAmount,
                x.Total,
                x.AmountPaid,
                x.BalanceDue,
                x.Lines.Count,
                x.Status != InvoiceStatus.Paid && x.DueDate < now,
                Math.Max(0, (int)(x.DueDate - now).TotalDays)
            )).ToList();

            return new PagedResult<InvoiceDto>(dtos, totalCount, request.Page, request.PageSize);
        }
    }

    // ===== Get Patient Invoices =====
    public class GetPatientInvoicesHandler : IRequestHandler<GetPatientInvoicesQuery, IReadOnlyList<InvoiceDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetPatientInvoicesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<InvoiceDto>> Handle(GetPatientInvoicesQuery request, CancellationToken ct)
        {
            var invoices = await _context.Invoices
                .Include(x => x.Patient)
                .Where(x => !x.IsDeleted && x.PatientId == request.PatientId)
                .OrderByDescending(x => x.Date)
                .ToListAsync(ct);

            var now = DateTime.Now;
            return invoices.Select(x => new InvoiceDto(
                x.Id,
                x.InvoiceNumber,
                x.PatientId,
                x.Patient?.FullName ?? "",
                x.ConsultationId,
                x.Date,
                x.DueDate,
                x.Status.ToString(),
                x.SubTotal,
                x.DiscountAmount,
                x.TaxAmount,
                x.Total,
                x.AmountPaid,
                x.BalanceDue,
                x.Lines.Count,
                x.Status != InvoiceStatus.Paid && x.DueDate < now,
                Math.Max(0, (int)(x.DueDate - now).TotalDays)
            )).ToList();
        }
    }

    // ===== Get Overdue Invoices =====
    public class GetOverdueInvoicesHandler : IRequestHandler<GetOverdueInvoicesQuery, IReadOnlyList<InvoiceDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetOverdueInvoicesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<InvoiceDto>> Handle(GetOverdueInvoicesQuery request, CancellationToken ct)
        {
            var now = DateTime.Now;
            var invoices = await _context.Invoices
                .Include(x => x.Patient)
                .Where(x => !x.IsDeleted &&
                    x.Status != InvoiceStatus.Paid &&
                    x.Status != InvoiceStatus.Cancelled &&
                    x.DueDate < now)
                .OrderBy(x => x.DueDate)
                .ToListAsync(ct);

            return invoices.Select(x => new InvoiceDto(
                x.Id,
                x.InvoiceNumber,
                x.PatientId,
                x.Patient?.FullName ?? "",
                x.ConsultationId,
                x.Date,
                x.DueDate,
                x.Status.ToString(),
                x.SubTotal,
                x.DiscountAmount,
                x.TaxAmount,
                x.Total,
                x.AmountPaid,
                x.BalanceDue,
                x.Lines.Count,
                true,
                (int)(now - x.DueDate).TotalDays
            )).ToList();
        }
    }

    // ===== Get Unpaid Summary =====
    public class GetUnpaidInvoicesSummaryHandler : IRequestHandler<GetUnpaidInvoicesSummaryQuery, UnpaidInvoicesSummaryDto>
    {
        private readonly IApplicationDbContext _context;

        public GetUnpaidInvoicesSummaryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UnpaidInvoicesSummaryDto> Handle(GetUnpaidInvoicesSummaryQuery request, CancellationToken ct)
        {
            var now = DateTime.Now;
            var invoices = await _context.Invoices
                .Where(x => !x.IsDeleted &&
                    x.Status != InvoiceStatus.Paid &&
                    x.Status != InvoiceStatus.Cancelled)
                .ToListAsync(ct);

            var overdue = invoices.Where(x => x.DueDate < now).ToList();

            return new UnpaidInvoicesSummaryDto(
                invoices.Count,
                invoices.Sum(x => x.Total),
                invoices.Sum(x => x.AmountPaid),
                invoices.Sum(x => x.BalanceDue),
                overdue.Count,
                overdue.Sum(x => x.BalanceDue)
            );
        }
    }
}
