using MediatR;
using DentalManager.Application.Common.Models;

namespace DentalManager.Application.Features.MasterData.Articles.DTOs;

// ============================================================
// FILTER (Request)
// ============================================================
public record ArticleFilter
{
    public string? SearchTerm { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? UnitId { get; set; }
    public Guid? PackagingId { get; set; }
    public Guid? VatRateId { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsBelowStock { get; set; }
    public bool? IsNearExpiry { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public string OrderBy { get; set; } = "Name";
    public bool Ascending { get; set; } = true;

    public ArticleFilter() { }
}

// ============================================================
// STATS
// ============================================================
public record ArticleStatsDto(
    int TotalCount,
    int ActiveCount,
    int InactiveCount,
    int OutOfStock,
    int BelowReorderLevel,
    int NearExpiry
);

// ============================================================
// ARTICLE DTO (liste paginée)
// ============================================================
public record ArticleDto(
    Guid Id,
    string Code,
    string? Barcode,
    string Name,
    string? Description,
    Guid CategoryId,
    string CategoryName,
    Guid UnitId,
    string UnitName,
    string? UnitSymbol,
    Guid? PackagingId,
    string? PackagingName,
    Guid? VatRateId,
    decimal? VatRateValue,
    decimal PurchasePrice,
    decimal SellingPrice,
    decimal Margin,
    decimal MarginPercent,
    int CurrentStock,
    int ReorderLevel,
    int MinStockLevel,
    int MaxStockLevel,
    bool RequiresPrescription,
    bool IsActive,
    bool IsBelowReorderLevel,
    bool IsBelowMinStock,
    bool IsOutOfStock,
    DateTime? ExpirationDate,
    int? DaysUntilExpiry,
    DateTime CreatedAt,
    DateTime? ModifiedAt
);

// ============================================================
// ARTICLE DETAIL DTO
// ============================================================
public record ArticleDetailDto(
    Guid Id,
    string Code,
    string? Barcode,
    string Name,
    string? Description,
    Guid CategoryId,
    string CategoryName,
    Guid UnitId,
    string UnitName,
    string? UnitSymbol,
    Guid? PackagingId,
    string? PackagingName,
    int? PackagingUnits,
    Guid? VatRateId,
    string? VatRateName,
    decimal? VatRateValue,
    decimal PurchasePrice,
    decimal SellingPrice,
    decimal Margin,
    decimal MarginPercent,
    int CurrentStock,
    int ReorderLevel,
    int MinStockLevel,
    int MaxStockLevel,
    bool RequiresPrescription,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? ModifiedAt,
    string? CreatedBy,
    IReadOnlyList<ArticleBatchDto> Batches,
    IReadOnlyList<ArticleMovementDto> RecentMovements
);

// ============================================================
// BATCH DTO
// ============================================================
public record ArticleBatchDto(
    Guid Id,
    string LotNumber,
    DateTime? ManufacturingDate,
    DateTime ExpirationDate,
    int Quantity,
    bool IsExpired,
    int DaysUntilExpiry,
    bool IsExpiringSoon
);

// ============================================================
// MOVEMENT DTO
// ============================================================
public record ArticleMovementDto(
    Guid Id,
    DateTime Date,
    string MovementType,
    int Quantity,
    string? Reference,
    string? Notes,
    string? CreatedBy
);

// ============================================================
// SELECT DTO (pour dropdowns)
// ============================================================
public record ArticleSelectDto(
    Guid Id,
    string Code,
    string Name,
    string? Barcode,
    int CurrentStock,
    decimal SellingPrice,
    decimal? VatRateValue
);
