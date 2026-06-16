using MediatR;
using DentalManager.Application.Common.Models;

namespace DentalManager.Application.Features.Stock.Items.DTOs;

// ===== DTOs =====
public record StockItemDto(
    Guid Id,
    string Code,
    string Barcode,
    string Name,
    string? Description,
    Guid CategoryId,
    string CategoryName,
    Guid UnitId,
    string UnitName,
    string? UnitSymbol,
    decimal PurchasePrice,
    decimal SellingPrice,
    Guid? VatRateId,
    decimal? VatRateValue,
    int CurrentStock,
    int ReorderLevel,
    int MinStockLevel,
    int MaxStockLevel,
    bool RequiresPrescription,
    bool IsActive,
    bool IsBelowReorderLevel,
    bool IsBelowMinStock,
    DateTime? CreatedAt,
    DateTime? ExpirationDate,
    int? DaysUntilExpiry
);

public record StockItemDetailDto(
    Guid Id,
    string Code,
    string Barcode,
    string Name,
    string? Description,
    Guid CategoryId,
    string CategoryName,
    Guid UnitId,
    string UnitName,
    string? UnitSymbol,
    decimal PurchasePrice,
    decimal SellingPrice,
    Guid? VatRateId,
    decimal? VatRateValue,
    int CurrentStock,
    int ReorderLevel,
    int MinStockLevel,
    int MaxStockLevel,
    bool RequiresPrescription,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? LastStockMovementAt,
    int? DaysUntilExpiry,
    IReadOnlyList<StockBatchDto> Batches,
    IReadOnlyList<StockMovementSummaryDto> RecentMovements
);

public record StockBatchDto(
    Guid Id,
    string LotNumber,
    DateTime? ManufacturingDate,
    DateTime ExpirationDate,
    int Quantity,
    bool IsExpired,
    int DaysUntilExpiry
);

public record StockMovementSummaryDto(
    Guid Id,
    DateTime Date,
    string MovementType,
    int Quantity,
    string? Reference,
    string? Notes
);

// ===== Commands =====
public record CreateStockItemCommand(
    string Code,
    string? Barcode,
    string Name,
    string? Description,
    Guid CategoryId,
    Guid UnitId,
    decimal PurchasePrice,
    decimal SellingPrice,
    Guid? VatRateId,
    int ReorderLevel,
    int MinStockLevel,
    int MaxStockLevel,
    bool RequiresPrescription,
    List<StockBatchCommand>? InitialBatches
) : IRequest<Result<Guid>>;

public record UpdateStockItemCommand(
    Guid Id,
    string Code,
    string? Barcode,
    string Name,
    string? Description,
    Guid CategoryId,
    Guid UnitId,
    decimal PurchasePrice,
    decimal SellingPrice,
    Guid? VatRateId,
    int ReorderLevel,
    int MinStockLevel,
    int MaxStockLevel,
    bool RequiresPrescription,
    bool IsActive
) : IRequest<Result<Guid>>;

public record DeleteStockItemCommand(Guid Id) : IRequest<Result<bool>>;

public record AdjustStockCommand(
    Guid StockItemId,
    int Quantity,
    StockMovementTypeCommand MovementType,
    string? LotNumber,
    DateTime? ExpirationDate,
    string? Reference,
    string? Notes
) : IRequest<Result<bool>>;

public record StockBatchCommand(
    string LotNumber,
    DateTime? ManufacturingDate,
    DateTime ExpirationDate,
    int Quantity
);

public enum StockMovementTypeCommand
{
    PurchaseReceipt = 1,
    Sale = 2,
    Adjustment = 3,
    Transfer = 4,
    Return = 5,
    ReturnToSupplier = 6,
    Sample = 7,
    Damaged = 8,
    Expiry = 9
}

// ===== Queries =====
public record GetStockItemByIdQuery(Guid Id) : IRequest<Result<StockItemDetailDto>>;

public record GetStockItemsWithPaginationQuery(
    string? SearchTerm,
    Guid? CategoryId,
    Guid? UnitId,
    bool? IsBelowStock,
    bool? IsActive,
    bool? IsNearExpiry,
    int Page = 1,
    int PageSize = 20,
    string OrderBy = "Name",
    bool Ascending = true
) : IRequest<PagedResult<StockItemDto>>;

public record SearchStockItemsQuery(
    string SearchTerm,
    bool IncludeInactive = false,
    int MaxResults = 50
) : IRequest<IReadOnlyList<StockItemDto>>;

public record GetStockAlertsQuery : IRequest<IReadOnlyList<StockAlertDto>>;

public record GetExpiryAlertsQuery(int DaysAhead = 30) : IRequest<IReadOnlyList<ExpiryAlertDto>>;

public record GetStockMovementsQuery(
    Guid? StockItemId,
    DateTime? FromDate,
    DateTime? ToDate,
    StockMovementTypeCommand? MovementType,
    int Page = 1,
    int PageSize = 50
) : IRequest<PagedResult<StockMovementDto>>;

// DTOs for alerts
public record StockAlertDto(
    Guid StockItemId,
    string Code,
    string Name,
    int CurrentStock,
    int ReorderLevel,
    int MinStockLevel,
    string AlertType // "BelowReorder", "BelowMin", "OutOfStock"
);

public record ExpiryAlertDto(
    Guid StockItemId,
    Guid BatchId,
    string Code,
    string Name,
    string LotNumber,
    DateTime ExpirationDate,
    int DaysUntilExpiry,
    int Quantity
);

public record StockMovementDto(
    Guid Id,
    Guid StockItemId,
    string StockItemCode,
    string StockItemName,
    string LotNumber,
    DateTime Date,
    string MovementType,
    int Quantity,
    decimal? UnitPrice,
    decimal? TotalPrice,
    string? Reference,
    string? Notes,
    string? CreatedBy,
    DateTime CreatedAt
);
