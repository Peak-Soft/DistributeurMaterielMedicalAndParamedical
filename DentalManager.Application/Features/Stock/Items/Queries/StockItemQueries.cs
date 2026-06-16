using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Stock.Items.DTOs;
using DentalManager.Domain.Enums;
using MapsterMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Stock.Items.Queries;

public static class StockItemQueries
{
    // ===== Get By Id =====
    public class GetStockItemByIdHandler : IRequestHandler<GetStockItemByIdQuery, Result<StockItemDetailDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetStockItemByIdHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Result<StockItemDetailDto>> Handle(GetStockItemByIdQuery request, CancellationToken ct)
        {
            var stockItem = await _context.StockItems
                .Include(x => x.Category)
                .Include(x => x.Unit)
                .Include(x => x.VatRate)
                .Include(x => x.Batches.Where(b => !b.IsDeleted && b.Quantity > 0))
                .Include(x => x.Movements.OrderByDescending(m => m.CreatedAt).Take(20))
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (stockItem == null)
                return Result<StockItemDetailDto>.Failure("Article introuvable");

            var batches = stockItem.Batches.Select(b => new StockBatchDto(
                b.Id,
                b.LotNumber,
                b.ManufacturingDate,
                b.ExpirationDate,
                b.Quantity,
                b.IsExpired,
                (int)(b.ExpirationDate - DateTime.Now).TotalDays
            )).ToList();

            var recentMovements = stockItem.Movements.Select(m => new StockMovementSummaryDto(
                m.Id,
                m.CreatedAt,
                m.MovementType.ToString(),
                m.Quantity,
                m.Reference,
                m.Notes
            )).ToList();

            var dto = new StockItemDetailDto(
                stockItem.Id,
                stockItem.Code,
                stockItem.Barcode ?? "",
                stockItem.Name,
                stockItem.Description,
                stockItem.CategoryId,
                stockItem.Category?.Name ?? "",
                stockItem.UnitId,
                stockItem.Unit?.Name ?? "",
                stockItem.Unit?.Symbol,
                stockItem.PurchasePrice,
                stockItem.SellingPrice,
                stockItem.VatRateId,
                stockItem.VatRate?.Rate,
                stockItem.CurrentStock,
                stockItem.ReorderLevel,
                stockItem.MinStockLevel,
                stockItem.MaxStockLevel,
                stockItem.RequiresPrescription,
                stockItem.IsActive,
                stockItem.CreatedAt,
                stockItem.Batches.OrderBy(b => b.ExpirationDate).FirstOrDefault()?.ExpirationDate,
                stockItem.Batches.OrderBy(b => b.ExpirationDate).FirstOrDefault() != null 
                    ? (int?)(stockItem.Batches.OrderBy(b => b.ExpirationDate).First().ExpirationDate - DateTime.Now).TotalDays
                    : null,
                batches,
                recentMovements
            );

            return Result<StockItemDetailDto>.Success(dto);
        }
    }

    // ===== Get With Pagination =====
    public class GetStockItemsWithPaginationHandler : IRequestHandler<GetStockItemsWithPaginationQuery, PagedResult<StockItemDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetStockItemsWithPaginationHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResult<StockItemDto>> Handle(GetStockItemsWithPaginationQuery request, CancellationToken ct)
        {
            var query = _context.StockItems
                .Include(x => x.Category)
                .Include(x => x.Unit)
                .Include(x => x.VatRate)
                .Include(x => x.Batches)
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            // Filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(x =>
                    x.Code.ToLower().Contains(search) ||
                    x.Name.ToLower().Contains(search) ||
                    (x.Barcode != null && x.Barcode.ToLower().Contains(search)));
            }

            if (request.CategoryId.HasValue)
                query = query.Where(x => x.CategoryId == request.CategoryId);

            if (request.UnitId.HasValue)
                query = query.Where(x => x.UnitId == request.UnitId);

            if (request.IsBelowStock == true)
                query = query.Where(x => x.CurrentStock <= x.ReorderLevel);

            if (request.IsActive.HasValue)
                query = query.Where(x => x.IsActive == request.IsActive);

            if (request.IsNearExpiry == true)
            {
                var expiryDate = DateTime.Now.AddDays(30);
                query = query.Where(x => x.Batches.Any(b => !b.IsDeleted && b.ExpirationDate <= expiryDate));
            }

            // Get total count
            var totalCount = await query.CountAsync(ct);

            // Sorting
            query = request.OrderBy.ToLower() switch
            {
                "code" => request.Ascending ? query.OrderBy(x => x.Code) : query.OrderByDescending(x => x.Code),
                "name" => request.Ascending ? query.OrderBy(x => x.Name) : query.OrderByDescending(x => x.Name),
                "stock" => request.Ascending ? query.OrderBy(x => x.CurrentStock) : query.OrderByDescending(x => x.CurrentStock),
                "price" => request.Ascending ? query.OrderBy(x => x.SellingPrice) : query.OrderByDescending(x => x.SellingPrice),
                "created" => request.Ascending ? query.OrderBy(x => x.CreatedAt) : query.OrderByDescending(x => x.CreatedAt),
                _ => request.Ascending ? query.OrderBy(x => x.Name) : query.OrderByDescending(x => x.Name)
            };

            // Pagination
            var items = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var dtos = items.Select(x => new StockItemDto(
                x.Id,
                x.Code,
                x.Barcode ?? "",
                x.Name,
                x.Description,
                x.CategoryId,
                x.Category?.Name ?? "",
                x.UnitId,
                x.Unit?.Name ?? "",
                x.Unit?.Symbol,
                x.PurchasePrice,
                x.SellingPrice,
                x.VatRateId,
                x.VatRate?.Rate,
                x.CurrentStock,
                x.ReorderLevel,
                x.MinStockLevel,
                x.MaxStockLevel,
                x.RequiresPrescription,
                x.IsActive,
                x.CurrentStock <= x.ReorderLevel,
                x.CurrentStock <= x.MinStockLevel,
                x.CreatedAt,
                x.Batches.OrderBy(b => b.ExpirationDate).FirstOrDefault()?.ExpirationDate,
                x.Batches.OrderBy(b => b.ExpirationDate).FirstOrDefault() != null
                    ? (int?)(x.Batches.OrderBy(b => b.ExpirationDate).First().ExpirationDate - DateTime.Now).TotalDays
                    : null
            )).ToList();

            return new PagedResult<StockItemDto>(dtos, totalCount, request.Page, request.PageSize);
        }
    }

    // ===== Search =====
    public class SearchStockItemsHandler : IRequestHandler<SearchStockItemsQuery, IReadOnlyList<StockItemDto>>
    {
        private readonly IApplicationDbContext _context;

        public SearchStockItemsHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<StockItemDto>> Handle(SearchStockItemsQuery request, CancellationToken ct)
        {
            var query = _context.StockItems
                .Include(x => x.Category)
                .Include(x => x.Unit)
                .Include(x => x.VatRate)
                .Include(x => x.Batches)
                .Where(x => !x.IsDeleted && x.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(x =>
                    x.Code.ToLower().Contains(search) ||
                    x.Name.ToLower().Contains(search) ||
                    (x.Barcode != null && x.Barcode.ToLower().Contains(search)));
            }

            if (!request.IncludeInactive)
                query = query.Where(x => x.IsActive);

            var items = await query
                .OrderBy(x => x.Name)
                .Take(request.MaxResults)
                .ToListAsync(ct);

            return items.Select(x => new StockItemDto(
                x.Id, x.Code, x.Barcode ?? "", x.Name, x.Description,
                x.CategoryId, x.Category?.Name ?? "",
                x.UnitId, x.Unit?.Name ?? "", x.Unit?.Symbol,
                x.PurchasePrice, x.SellingPrice,
                x.VatRateId, x.VatRate?.Rate, x.CurrentStock,
                x.ReorderLevel, x.MinStockLevel, x.MaxStockLevel,
                x.RequiresPrescription, x.IsActive,
                x.CurrentStock <= x.ReorderLevel, x.CurrentStock <= x.MinStockLevel,
                x.CreatedAt, null, null
            )).ToList();
        }
    }

    // ===== Stock Alerts =====
    public class GetStockAlertsHandler : IRequestHandler<GetStockAlertsQuery, IReadOnlyList<StockAlertDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetStockAlertsHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<StockAlertDto>> Handle(GetStockAlertsQuery request, CancellationToken ct)
        {
            var items = await _context.StockItems
                .Where(x => !x.IsDeleted && x.IsActive && x.CurrentStock <= x.ReorderLevel)
                .ToListAsync(ct);

            return items.Select(x =>
            {
                string alertType;
                if (x.CurrentStock <= 0)
                    alertType = "OutOfStock";
                else if (x.CurrentStock <= x.MinStockLevel)
                    alertType = "BelowMin";
                else
                    alertType = "BelowReorder";

                return new StockAlertDto(
                    x.Id, x.Code, x.Name, x.CurrentStock,
                    x.ReorderLevel, x.MinStockLevel, alertType);
            }).ToList();
        }
    }

    // ===== Expiry Alerts =====
    public class GetExpiryAlertsHandler : IRequestHandler<GetExpiryAlertsQuery, IReadOnlyList<ExpiryAlertDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetExpiryAlertsHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ExpiryAlertDto>> Handle(GetExpiryAlertsQuery request, CancellationToken ct)
        {
            var expiryDate = DateTime.Now.AddDays(request.DaysAhead);

            var batches = await _context.StockBatches
                .Include(x => x.StockItem)
                .Where(x => !x.IsDeleted && x.Quantity > 0 && x.ExpirationDate <= expiryDate)
                .OrderBy(x => x.ExpirationDate)
                .ToListAsync(ct);

            return batches.Select(x => new ExpiryAlertDto(
                x.StockItemId,
                x.Id,
                x.StockItem?.Code ?? "",
                x.StockItem?.Name ?? "",
                x.LotNumber,
                x.ExpirationDate,
                (int)(x.ExpirationDate - DateTime.Now).TotalDays,
                x.Quantity
            )).ToList();
        }
    }

    // ===== Stock Movements =====
    public class GetStockMovementsHandler : IRequestHandler<GetStockMovementsQuery, PagedResult<StockMovementDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetStockMovementsHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<StockMovementDto>> Handle(GetStockMovementsQuery request, CancellationToken ct)
        {
            var query = _context.StockMovements
                .Include(x => x.StockItem)
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            if (request.StockItemId.HasValue)
                query = query.Where(x => x.StockItemId == request.StockItemId);

            if (request.FromDate.HasValue)
                query = query.Where(x => x.CreatedAt >= request.FromDate);

            if (request.ToDate.HasValue)
                query = query.Where(x => x.CreatedAt <= request.ToDate);

            if (request.MovementType.HasValue)
                query = query.Where(x => x.MovementType == (StockMovementType)request.MovementType);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var dtos = items.Select(x => new StockMovementDto(
                x.Id,
                x.StockItemId,
                x.StockItem?.Code ?? "",
                x.StockItem?.Name ?? "",
                x.LotNumber ?? "",
                x.CreatedAt,
                x.MovementType.ToString(),
                x.Quantity,
                x.UnitPrice,
                x.UnitPrice * x.Quantity,
                x.Reference,
                x.Notes,
                x.CreatedBy,
                x.CreatedAt
            )).ToList();

            return new PagedResult<StockMovementDto>(dtos, totalCount, request.Page, request.PageSize);
        }
    }
}
