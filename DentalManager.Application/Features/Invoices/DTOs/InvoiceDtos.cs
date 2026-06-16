using MediatR;
using DentalManager.Application.Common.Models;

namespace DentalManager.Application.Features.Invoices.DTOs;

// ===== DTOs =====
public record InvoiceDto(
    Guid Id,
    string InvoiceNumber,
    Guid PatientId,
    string PatientName,
    Guid? ConsultationId,
    DateTime Date,
    DateTime DueDate,
    string Status,
    decimal SubTotal,
    decimal DiscountAmount,
    decimal TaxAmount,
    decimal Total,
    decimal AmountPaid,
    decimal BalanceDue,
    int LineCount,
    bool IsOverdue,
    int DaysUntilDue
);

public record InvoiceDetailDto(
    Guid Id,
    string InvoiceNumber,
    Guid PatientId,
    string PatientName,
    string PatientCode,
    string? PatientPhone,
    Guid? ConsultationId,
    string? ConsultationNumber,
    DateTime Date,
    DateTime DueDate,
    string Status,
    decimal SubTotal,
    decimal DiscountPercent,
    decimal DiscountAmount,
    decimal TaxAmount,
    decimal Total,
    decimal AmountPaid,
    decimal BalanceDue,
    string? Notes,
    IReadOnlyList<InvoiceLineDto> Lines,
    IReadOnlyList<PaymentDto> Payments,
    bool IsOverdue,
    DateTime CreatedAt
);

public record InvoiceLineDto(
    Guid Id,
    Guid? StockItemId,
    string? StockItemCode,
    string? StockItemName,
    string? ActCode,
    string? ActName,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal VatRate,
    decimal Total,
    decimal TotalWithVat
);

public record PaymentDto(
    Guid Id,
    string PaymentNumber,
    DateTime Date,
    decimal Amount,
    string PaymentMethod,
    string? Reference,
    string? Notes,
    DateTime CreatedAt
);

// ===== Commands =====
public record CreateInvoiceCommand(
    Guid PatientId,
    Guid? ConsultationId,
    DateTime Date,
    DateTime DueDate,
    decimal DiscountPercent,
    string? Notes,
    List<CreateInvoiceLineCommand> Lines
) : IRequest<Result<Guid>>;

public record CreateInvoiceLineCommand(
    Guid? StockItemId,
    Guid? ActId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal VatRate
);

public record UpdateInvoiceCommand(
    Guid Id,
    Guid PatientId,
    DateTime Date,
    DateTime DueDate,
    decimal DiscountPercent,
    string Status,
    string? Notes,
    List<UpdateInvoiceLineCommand> Lines
) : IRequest<Result<Guid>>;

public record UpdateInvoiceLineCommand(
    Guid? Id,
    Guid? StockItemId,
    Guid? ActId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal VatRate
);

public record DeleteInvoiceCommand(Guid Id) : IRequest<Result<bool>>;

public record ValidateInvoiceCommand(Guid Id) : IRequest<Result<Guid>>;

public record CancelInvoiceCommand(Guid Id, string Reason) : IRequest<Result<bool>>;

public record RecordPaymentCommand(
    Guid InvoiceId,
    decimal Amount,
    string PaymentMethod,
    string? Reference,
    string? Notes
) : IRequest<Result<Guid>>;

public record RefundPaymentCommand(Guid PaymentId, decimal Amount, string Reason) : IRequest<Result<Guid>>;

// ===== Queries =====
public record GetInvoiceByIdQuery(Guid Id) : IRequest<Result<InvoiceDetailDto>>;

public record GetInvoicesWithPaginationQuery(
    string? SearchTerm,
    Guid? PatientId,
    string? Status,
    DateTime? FromDate,
    DateTime? ToDate,
    bool? IsOverdue,
    int Page = 1,
    int PageSize = 20
) : IRequest<PagedResult<InvoiceDto>>;

public record GetPatientInvoicesQuery(Guid PatientId) : IRequest<IReadOnlyList<InvoiceDto>>;

public record GetOverdueInvoicesQuery : IRequest<IReadOnlyList<InvoiceDto>>;

public record GetInvoicePaymentsQuery(Guid InvoiceId) : IRequest<IReadOnlyList<PaymentDto>>;

public record GetUnpaidInvoicesSummaryQuery : IRequest<UnpaidInvoicesSummaryDto>;

public record UnpaidInvoicesSummaryDto(
    int TotalCount,
    decimal TotalAmount,
    decimal TotalPaid,
    decimal TotalDue,
    int OverdueCount,
    decimal OverdueAmount
);
