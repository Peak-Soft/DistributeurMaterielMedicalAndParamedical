using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Purchases.Orders.DTOs;
using DentalManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Purchases.Orders.Queries;

public static class PurchaseOrderQueries
{
    // ===== Get By Id =====
    public class GetPurchaseOrderByIdHandler : IRequestHandler<GetPurchaseOrderByIdQuery, Result<PurchaseOrderDetailDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetPurchaseOrderByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PurchaseOrderDetailDto>> Handle(GetPurchaseOrderByIdQuery request, CancellationToken ct)
        {
            var order = await _context.PurchaseOrders
                .Include(x => x.Supplier)
                .Include(x => x.Lines).ThenInclude(l => l.StockItem).ThenInclude(s => s.Unit)
                .Include(x => x.Lines).ThenInclude(l => l.StockItem).ThenInclude(s => s.VatRate)
                .Include(x => x.Receipts).ThenInclude(r => r.Lines)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (order == null)
                return Result<PurchaseOrderDetailDto>.Failure("Commande introuvable");

            var lines = order.Lines.Select(l => new PurchaseOrderLineDto(
                l.Id,
                l.StockItemId,
                l.StockItem?.Code ?? "",
                l.StockItem?.Name ?? "",
                l.StockItem?.Barcode,
                l.StockItem?.Unit?.Name ?? "",
                l.Quantity,
                l.OrderedQuantity,
                l.ReceivedQuantity,
                l.UnitPrice,
                l.Quantity * l.UnitPrice,
                l.VatRate,
                l.ReceivedQuantity >= l.OrderedQuantity
            )).ToList();

            var receipts = order.Receipts.Select(r => new PurchaseReceiptDto(
                r.Id,
                r.ReceiptNumber,
                r.Date,
                r.Status.ToString(),
                r.Lines.Select(l => new PurchaseReceiptLineDto(
                    l.Id,
                    l.StockItemId,
                    l.StockItem?.Code ?? "",
                    l.StockItem?.Name ?? "",
                    l.LotNumber,
                    l.ExpirationDate,
                    l.Quantity,
                    l.UnitPrice
                )).ToList(),
                r.Lines.Sum(l => l.Quantity * l.UnitPrice)
            )).ToList();

            var dto = new PurchaseOrderDetailDto(
                order.Id,
                order.OrderNumber,
                order.SupplierId,
                order.Supplier?.Name ?? "",
                order.Supplier?.Code ?? "",
                order.Supplier?.ContactPerson,
                order.Supplier?.Phone,
                order.Supplier?.Email,
                order.Date,
                order.ExpectedDeliveryDate,
                order.Status.ToString(),
                order.Lines.Sum(l => l.Quantity * l.UnitPrice),
                order.Lines.Sum(l => l.Quantity * l.UnitPrice * l.VatRate),
                order.Lines.Sum(l => l.Quantity * l.UnitPrice * (1 + l.VatRate)),
                order.Notes,
                lines,
                receipts,
                order.CreatedAt,
                order.UpdatedAt
            );

            return Result<PurchaseOrderDetailDto>.Success(dto);
        }
    }

    // ===== Get With Pagination =====
    public class GetPurchaseOrdersWithPaginationHandler : IRequestHandler<GetPurchaseOrdersWithPaginationQuery, PagedResult<PurchaseOrderDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetPurchaseOrdersWithPaginationHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<PurchaseOrderDto>> Handle(GetPurchaseOrdersWithPaginationQuery request, CancellationToken ct)
        {
            var query = _context.PurchaseOrders
                .Include(x => x.Supplier)
                .Include(x => x.Lines)
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            // Filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(x =>
                    x.OrderNumber.ToLower().Contains(search) ||
                    x.Supplier.Name.ToLower().Contains(search));
            }

            if (request.SupplierId.HasValue)
                query = query.Where(x => x.SupplierId == request.SupplierId);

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

            var dtos = items.Select(x => new PurchaseOrderDto(
                x.Id,
                x.OrderNumber,
                x.SupplierId,
                x.Supplier?.Name ?? "",
                x.Date,
                x.ExpectedDeliveryDate,
                x.Status.ToString(),
                x.Lines.Sum(l => l.Quantity * l.UnitPrice),
                x.Lines.Sum(l => l.Quantity * l.UnitPrice * l.VatRate),
                x.Lines.Sum(l => l.Quantity * l.UnitPrice * (1 + l.VatRate)),
                x.Notes,
                x.Lines.Count,
                x.Lines.Count(l => l.ReceivedQuantity >= l.OrderedQuantity),
                x.CreatedAt
            )).ToList();

            return new PagedResult<PurchaseOrderDto>(dtos, totalCount, request.Page, request.PageSize);
        }
    }

    // ===== Get Pending Receipt =====
    public class GetPurchaseOrdersPendingReceiptHandler : IRequestHandler<GetPurchaseOrdersPendingReceiptQuery, IReadOnlyList<PurchaseOrderDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetPurchaseOrdersPendingReceiptHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<PurchaseOrderDto>> Handle(GetPurchaseOrdersPendingReceiptQuery request, CancellationToken ct)
        {
            var orders = await _context.PurchaseOrders
                .Include(x => x.Supplier)
                .Include(x => x.Lines)
                .Where(x => !x.IsDeleted &&
                    (x.Status == PurchaseOrderStatus.Sent || x.Status == PurchaseOrderStatus.PartiallyReceived))
                .OrderBy(x => x.ExpectedDeliveryDate)
                .ToListAsync(ct);

            return orders.Select(x => new PurchaseOrderDto(
                x.Id,
                x.OrderNumber,
                x.SupplierId,
                x.Supplier?.Name ?? "",
                x.Date,
                x.ExpectedDeliveryDate,
                x.Status.ToString(),
                x.Lines.Sum(l => l.Quantity * l.UnitPrice),
                x.Lines.Sum(l => l.Quantity * l.UnitPrice * l.VatRate),
                x.Lines.Sum(l => l.Quantity * l.UnitPrice * (1 + l.VatRate)),
                x.Notes,
                x.Lines.Count,
                x.Lines.Count(l => l.ReceivedQuantity >= l.OrderedQuantity),
                x.CreatedAt
            )).ToList();
        }
    }

    // ===== Get Receipt By Id =====
    public class GetPurchaseReceiptByIdHandler : IRequestHandler<GetPurchaseReceiptByIdQuery, Result<PurchaseReceiptDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetPurchaseReceiptByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PurchaseReceiptDto>> Handle(GetPurchaseReceiptByIdQuery request, CancellationToken ct)
        {
            var receipt = await _context.PurchaseReceipts
                .Include(x => x.Lines).ThenInclude(l => l.StockItem)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (receipt == null)
                return Result<PurchaseReceiptDto>.Failure("Réception introuvable");

            var dto = new PurchaseReceiptDto(
                receipt.Id,
                receipt.ReceiptNumber,
                receipt.Date,
                receipt.Status.ToString(),
                receipt.Lines.Select(l => new PurchaseReceiptLineDto(
                    l.Id,
                    l.StockItemId,
                    l.StockItem?.Code ?? "",
                    l.StockItem?.Name ?? "",
                    l.LotNumber,
                    l.ExpirationDate,
                    l.Quantity,
                    l.UnitPrice
                )).ToList(),
                receipt.Lines.Sum(l => l.Quantity * l.UnitPrice)
            );

            return Result<PurchaseReceiptDto>.Success(dto);
        }
    }
}
