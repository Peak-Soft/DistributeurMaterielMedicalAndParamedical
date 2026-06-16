using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.MasterData.Articles.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.MasterData.Articles.Queries;

#pragma warning disable CS8604 // nullable ref

// ============================================================
// GET LIST (paginated + filtered)
// ============================================================
public record GetArticlesListQuery(ArticleFilter Filter) : IRequest<PagedResult<ArticleDto>>;

public class GetArticlesListHandler : IRequestHandler<GetArticlesListQuery, PagedResult<ArticleDto>>
{
    private readonly IApplicationDbContext _context;

    public GetArticlesListHandler(IApplicationDbContext context) => _context = context;

    public async Task<PagedResult<ArticleDto>> Handle(GetArticlesListQuery request, CancellationToken ct)
    {
        var f = request.Filter;

        var query = _context.StockItems
            .Include(x => x.Category)
            .Include(x => x.Unit)
            .Include(x => x.Packaging)
            .Include(x => x.VatRate)
            .Include(x => x.Batches.Where(b => !b.IsDeleted))
            .Where(x => !x.IsDeleted)
            .AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(f.SearchTerm))
        {
            var s = f.SearchTerm.Trim().ToLower();
            query = query.Where(x =>
                x.Code.ToLower().Contains(s) ||
                x.Name.ToLower().Contains(s) ||
                (x.Barcode != null && x.Barcode.ToLower().Contains(s)) ||
                (x.Description != null && x.Description.ToLower().Contains(s)));
        }

        // Filters
        if (f.CategoryId.HasValue)
            query = query.Where(x => x.CategoryId == f.CategoryId.Value);

        if (f.UnitId.HasValue)
            query = query.Where(x => x.UnitId == f.UnitId.Value);

        if (f.PackagingId.HasValue)
            query = query.Where(x => x.PackagingId == f.PackagingId.Value);

        if (f.VatRateId.HasValue)
            query = query.Where(x => x.VatRateId == f.VatRateId.Value);

        if (f.IsActive.HasValue)
            query = query.Where(x => x.IsActive == f.IsActive.Value);

        if (f.IsBelowStock == true)
            query = query.Where(x => x.CurrentStock <= x.ReorderLevel);

        if (f.IsNearExpiry == true)
        {
            var expiryThreshold = DateTime.Now.AddDays(30);
            query = query.Where(x => x.Batches
                .Any(b => !b.IsDeleted && b.ExpirationDate <= expiryThreshold && b.Quantity > 0));
        }

        // Stats for metadata
        var totalCount = await query.CountAsync(ct);

        // Sorting
        query = f.OrderBy.ToLower() switch
        {
            "code" => f.Ascending ? query.OrderBy(x => x.Code) : query.OrderByDescending(x => x.Code),
            "name" => f.Ascending ? query.OrderBy(x => x.Name) : query.OrderByDescending(x => x.Name),
            "stock" => f.Ascending ? query.OrderBy(x => x.CurrentStock) : query.OrderByDescending(x => x.CurrentStock),
            "price" => f.Ascending ? query.OrderBy(x => x.SellingPrice) : query.OrderByDescending(x => x.SellingPrice),
            "created" => f.Ascending ? query.OrderBy(x => x.CreatedAt) : query.OrderByDescending(x => x.CreatedAt),
            "margin" => f.Ascending
                ? query.OrderBy(x => x.PurchasePrice > 0 ? (x.SellingPrice - x.PurchasePrice) / x.PurchasePrice : 0)
                : query.OrderByDescending(x => x.PurchasePrice > 0 ? (x.SellingPrice - x.PurchasePrice) / x.PurchasePrice : 0),
            _ => f.Ascending ? query.OrderBy(x => x.Name) : query.OrderByDescending(x => x.Name)
        };

        // Pagination
        var items = await query
            .Skip((f.Page - 1) * f.PageSize)
            .Take(f.PageSize)
            .ToListAsync(ct);

        var dtos = items.Select(MapToDto).ToList();
        return new PagedResult<ArticleDto>(dtos, totalCount, f.Page, f.PageSize);
    }

    private static ArticleDto MapToDto(Domain.Entities.StockItem x)
    {
        var margin = x.SellingPrice - x.PurchasePrice;
        var marginPct = x.PurchasePrice > 0 ? margin / x.PurchasePrice * 100 : 0;
        var earliestBatch = x.Batches
            .Where(b => !b.IsDeleted && b.Quantity > 0)
            .OrderBy(b => b.ExpirationDate)
            .FirstOrDefault();

        return new ArticleDto(
            x.Id, x.Code, x.Barcode, x.Name, x.Description,
            x.CategoryId, x.Category?.Name ?? "",
            x.UnitId, x.Unit?.Name ?? "", x.Unit?.Symbol,
            x.PackagingId, x.Packaging?.Name,
            x.VatRateId, x.VatRate?.Rate,
            x.PurchasePrice, x.SellingPrice,
            margin, marginPct,
            x.CurrentStock, x.ReorderLevel, x.MinStockLevel, x.MaxStockLevel,
            x.RequiresPrescription, x.IsActive,
            x.CurrentStock <= x.ReorderLevel,
            x.CurrentStock <= x.MinStockLevel,
            x.CurrentStock <= 0,
            earliestBatch?.ExpirationDate,
            earliestBatch != null ? (int)(earliestBatch.ExpirationDate - DateTime.Now).TotalDays : null,
            x.CreatedAt, x.ModifiedAt
        );
    }
}

// ============================================================
// GET BY ID (detail)
// ============================================================
public record GetArticleByIdQuery(Guid Id) : IRequest<Result<ArticleDetailDto>>;

public class GetArticleByIdHandler : IRequestHandler<GetArticleByIdQuery, Result<ArticleDetailDto>>
{
    private readonly IApplicationDbContext _context;

    public GetArticleByIdHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<ArticleDetailDto>> Handle(GetArticleByIdQuery request, CancellationToken ct)
    {
        var x = await _context.StockItems
            .Include(a => a.Category)
            .Include(a => a.Unit)
            .Include(a => a.Packaging)
            .Include(a => a.VatRate)
            .Include(a => a.Batches.Where(b => !b.IsDeleted))
            .Include(a => a.Movements.OrderByDescending(m => m.CreatedAt).Take(20).Where(m => !m.IsDeleted))
            .FirstOrDefaultAsync(a => a.Id == request.Id && !a.IsDeleted, ct);

        if (x == null)
            return Result<ArticleDetailDto>.Failure("Article introuvable");

        var margin = x.SellingPrice - x.PurchasePrice;
        var marginPct = x.PurchasePrice > 0 ? margin / x.PurchasePrice * 100 : 0;

        var batches = x.Batches
            .OrderBy(b => b.ExpirationDate)
            .Select(b => new ArticleBatchDto(
                b.Id, b.LotNumber, b.ManufacturingDate, b.ExpirationDate,
                b.Quantity, b.IsExpired,
                (int)(b.ExpirationDate - DateTime.Now).TotalDays,
                b.ExpirationDate <= DateTime.Now.AddDays(30)
            )).ToList();

        var movements = x.Movements
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new ArticleMovementDto(
                m.Id, m.CreatedAt, m.MovementType.ToString(),
                m.Quantity, m.Reference, m.Notes, m.CreatedBy
            )).ToList();

        return Result<ArticleDetailDto>.Success(new ArticleDetailDto(
            x.Id, x.Code, x.Barcode, x.Name, x.Description,
            x.CategoryId, x.Category?.Name ?? "",
            x.UnitId, x.Unit?.Name ?? "", x.Unit?.Symbol,
            x.PackagingId, x.Packaging?.Name, x.Packaging?.UnitsPerPackage,
            x.VatRateId, x.VatRate?.Name, x.VatRate?.Rate,
            x.PurchasePrice, x.SellingPrice, margin, marginPct,
            x.CurrentStock, x.ReorderLevel, x.MinStockLevel, x.MaxStockLevel,
            x.RequiresPrescription, x.IsActive,
            x.CreatedAt, x.ModifiedAt, x.CreatedBy,
            batches, movements
        ));
    }
}

// ============================================================
// SEARCH (autocomplete)
// ============================================================
public record SearchArticlesQuery(
    string SearchTerm,
    bool IncludeInactive = false,
    int MaxResults = 20
) : IRequest<IReadOnlyList<ArticleSelectDto>>;

public class SearchArticlesHandler : IRequestHandler<SearchArticlesQuery, IReadOnlyList<ArticleSelectDto>>
{
    private readonly IApplicationDbContext _context;

    public SearchArticlesHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<ArticleSelectDto>> Handle(SearchArticlesQuery request, CancellationToken ct)
    {
        var query = _context.StockItems
            .Include(x => x.VatRate)
            .Where(x => !x.IsDeleted && (request.IncludeInactive || x.IsActive))
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var s = request.SearchTerm.Trim().ToLower();
            query = query.Where(x =>
                x.Code.ToLower().Contains(s) ||
                x.Name.ToLower().Contains(s) ||
                (x.Barcode != null && x.Barcode.ToLower().Contains(s)));
        }

        return await query
            .OrderBy(x => x.Name)
            .Take(request.MaxResults)
            .Select(x => new ArticleSelectDto(
                x.Id, x.Code, x.Name, x.Barcode,
                x.CurrentStock, x.SellingPrice, x.VatRate!.Rate))
            .ToListAsync(ct);
    }
}

// ============================================================
// STATS (for dashboard)
// ============================================================
public record GetArticleStatsQuery() : IRequest<ArticleStatsDto>;

public class GetArticleStatsHandler : IRequestHandler<GetArticleStatsQuery, ArticleStatsDto>
{
    private readonly IApplicationDbContext _context;

    public GetArticleStatsHandler(IApplicationDbContext context) => _context = context;

    public async Task<ArticleStatsDto> Handle(GetArticleStatsQuery request, CancellationToken ct)
    {
        var all = await _context.StockItems
            .Include(x => x.Batches.Where(b => !b.IsDeleted))
            .Where(x => !x.IsDeleted)
            .ToListAsync(ct);

        var active = all.Where(x => x.IsActive).ToList();
        var inactive = all.Where(x => !x.IsActive).ToList();
        var expiryThreshold = DateTime.Now.AddDays(30);

        return new ArticleStatsDto(
            TotalCount: all.Count,
            ActiveCount: active.Count,
            InactiveCount: inactive.Count,
            OutOfStock: all.Count(x => x.CurrentStock <= 0),
            BelowReorderLevel: all.Count(x => x.CurrentStock > 0 && x.CurrentStock <= x.ReorderLevel),
            NearExpiry: all.SelectMany(x => x.Batches)
                .Count(b => b.Quantity > 0 && b.ExpirationDate <= expiryThreshold)
        );
    }
}

#pragma warning restore CS8604
