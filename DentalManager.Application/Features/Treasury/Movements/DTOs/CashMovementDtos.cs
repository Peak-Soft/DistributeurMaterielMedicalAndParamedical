using MediatR;
using DentalManager.Application.Common.Models;

namespace DentalManager.Application.Features.Treasury.Movements.DTOs;

// ===== DTOs =====
public record CashMovementDto(
    Guid Id,
    string MovementNumber,
    DateTime Date,
    string Type,
    string Category,
    decimal Amount,
    string PaymentMethod,
    string? Reference,
    string Description,
    bool IsReconciled,
    DateTime? ReconciledAt,
    Guid? PaymentId,
    string? PaymentNumber,
    DateTime CreatedAt
);

public record CashMovementDetailDto(
    Guid Id,
    string MovementNumber,
    DateTime Date,
    string Type,
    string Category,
    decimal Amount,
    string PaymentMethod,
    string? Reference,
    string Description,
    bool IsReconciled,
    DateTime? ReconciledAt,
    Guid? BankStatementLineId,
    DateTime CreatedAt,
    string CreatedBy
);

// Bank Reconciliation
public record BankStatementLineDto(
    Guid Id,
    DateTime Date,
    string Description,
    decimal Amount,
    string? Reference,
    bool IsReconciled,
    Guid? CashMovementId
);

public record ReconciliationResultDto(
    int TotalReconciled,
    decimal TotalAmount,
    IReadOnlyList<CashMovementDto> ReconciledMovements,
    IReadOnlyList<string> Errors
);

// Treasury Summary
public record TreasurySummaryDto(
    decimal CashOnHand,
    decimal TodayIncome,
    decimal TodayExpense,
    decimal WeekIncome,
    decimal WeekExpense,
    decimal MonthIncome,
    decimal MonthExpense,
    decimal UnreconciledAmount,
    decimal BankBalance
);

// ===== Commands =====
public record CreateCashMovementCommand(
    DateTime Date,
    string Type,
    string Category,
    decimal Amount,
    string PaymentMethod,
    string? Reference,
    string Description
) : IRequest<Result<Guid>>;

public record UpdateCashMovementCommand(
    Guid Id,
    DateTime Date,
    string Type,
    string Category,
    decimal Amount,
    string PaymentMethod,
    string? Reference,
    string Description
) : IRequest<Result<Guid>>;

public record DeleteCashMovementCommand(Guid Id) : IRequest<Result<bool>>;

public record ReconcileCashMovementCommand(
    Guid CashMovementId,
    Guid BankStatementLineId
) : IRequest<Result<Guid>>;

public record UnreconcileCashMovementCommand(Guid CashMovementId) : IRequest<Result<bool>>;

// ===== Queries =====
public record GetCashMovementByIdQuery(Guid Id) : IRequest<Result<CashMovementDetailDto>>;

public record GetCashMovementsWithPaginationQuery(
    string? Type,
    string? Category,
    DateTime? FromDate,
    DateTime? ToDate,
    bool? IsReconciled,
    int Page = 1,
    int PageSize = 50
) : IRequest<PagedResult<CashMovementDto>>;

public record GetDailyCashReportQuery(DateTime Date) : IRequest<DailyCashReportDto>;

public record DailyCashReportDto(
    DateTime Date,
    decimal OpeningBalance,
    decimal ClosingBalance,
    decimal TotalIncome,
    decimal TotalExpense,
    IReadOnlyList<CashMovementDto> Movements,
    IReadOnlyList<CashCountDto> CashCounts,
    decimal Difference
);

public record CashCountDto(
    string Denomination,
    int Quantity,
    decimal Total
);

public record GetTreasurySummaryQuery : IRequest<TreasurySummaryDto>;

public record GetReconciliationCandidatesQuery(
    DateTime FromDate,
    DateTime ToDate,
    decimal? Amount // Optional filter
) : IRequest<IReadOnlyList<ReconciliationCandidateDto>>;

public record ReconciliationCandidateDto(
    Guid CashMovementId,
    string MovementNumber,
    DateTime Date,
    decimal Amount,
    string? Reference,
    bool IsReconciled
);
