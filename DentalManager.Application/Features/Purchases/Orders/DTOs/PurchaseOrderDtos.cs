using MediatR;
using DentalManager.Application.Common.Models;

namespace DentalManager.Application.Features.Purchases.Orders.DTOs;

// ===== DTOs =====
public record PurchaseOrderDto(
    Guid Id,
    string OrderNumber,
    Guid SupplierId,
    string SupplierName,
    DateTime Date,
    DateTime ExpectedDeliveryDate,
    string Status,
    decimal SubTotal,
    decimal TaxAmount,
    decimal Total,
    string? Notes,
    int TotalItems,
    int ReceivedItems,
    DateTime? CreatedAt
);

public record PurchaseOrderDetailDto(
    Guid Id,
    string OrderNumber,
    Guid SupplierId,
    string SupplierName,
    string SupplierCode,
    string? SupplierContact,
    string? SupplierPhone,
    string? SupplierEmail,
    DateTime Date,
    DateTime ExpectedDeliveryDate,
    string Status,
    decimal SubTotal,
    decimal TaxAmount,
    decimal Total,
    string? Notes,
    IReadOnlyList<PurchaseOrderLineDto> Lines,
    IReadOnlyList<PurchaseReceiptDto> Receipts,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record PurchaseOrderLineDto(
    Guid Id,
    Guid StockItemId,
    string StockItemCode,
    string StockItemName,
    string? Barcode,
    string UnitOfMeasure,
    decimal Quantity,
    decimal OrderedQuantity,
    decimal ReceivedQuantity,
    decimal UnitPrice,
    decimal TotalPrice,
    decimal VatRate,
    bool IsFullyReceived
);

public record PurchaseReceiptDto(
    Guid Id,
    string ReceiptNumber,
    DateTime Date,
    string Status,
    IReadOnlyList<PurchaseReceiptLineDto> Lines,
    decimal Total
);

public record PurchaseReceiptLineDto(
    Guid Id,
    Guid StockItemId,
    string StockItemCode,
    string StockItemName,
    string LotNumber,
    DateTime ExpirationDate,
    decimal Quantity,
    decimal UnitPrice
);

// ===== Commands =====
public record CreatePurchaseOrderCommand(
    Guid SupplierId,
    DateTime Date,
    DateTime ExpectedDeliveryDate,
    string? Notes,
    List<CreatePurchaseOrderLineCommand> Lines
) : IRequest<Result<Guid>>;

public record CreatePurchaseOrderLineCommand(
    Guid StockItemId,
    decimal Quantity,
    decimal UnitPrice
);

public record UpdatePurchaseOrderCommand(
    Guid Id,
    Guid SupplierId,
    DateTime Date,
    DateTime ExpectedDeliveryDate,
    string Status,
    string? Notes,
    List<UpdatePurchaseOrderLineCommand> Lines
) : IRequest<Result<Guid>>;

public record UpdatePurchaseOrderLineCommand(
    Guid? Id,
    Guid StockItemId,
    decimal Quantity,
    decimal UnitPrice
);

public record DeletePurchaseOrderCommand(Guid Id) : IRequest<Result<bool>>;

public record ValidatePurchaseOrderCommand(Guid Id) : IRequest<Result<Guid>>;

public record CancelPurchaseOrderCommand(Guid Id, string Reason) : IRequest<Result<Guid>>;

public record ReceivePurchaseOrderCommand(
    Guid OrderId,
    List<ReceivePurchaseOrderLineCommand> Lines
) : IRequest<Result<Guid>>;

public record ReceivePurchaseOrderLineCommand(
    Guid StockItemId,
    decimal Quantity,
    string LotNumber,
    DateTime ExpirationDate,
    decimal UnitPrice
);

// ===== Queries =====
public record GetPurchaseOrderByIdQuery(Guid Id) : IRequest<Result<PurchaseOrderDetailDto>>;

public record GetPurchaseOrdersWithPaginationQuery(
    string? SearchTerm,
    Guid? SupplierId,
    string? Status,
    DateTime? FromDate,
    DateTime? ToDate,
    int Page = 1,
    int PageSize = 20
) : IRequest<PagedResult<PurchaseOrderDto>>;

public record GetPurchaseOrdersPendingReceiptQuery : IRequest<IReadOnlyList<PurchaseOrderDto>>;

public record GetPurchaseReceiptByIdQuery(Guid Id) : IRequest<Result<PurchaseReceiptDto>>;
