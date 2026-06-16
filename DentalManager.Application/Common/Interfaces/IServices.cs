using System.Linq.Expressions;
using DentalManager.Domain.Enums;
using DentalManager.Application.Features.Stock.Items.DTOs;

namespace DentalManager.Application.Common.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(T entity, CancellationToken ct = default);
    Task DeleteAsync(T entity, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
}

public interface IReadRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
}

public interface IWriteRepository<T> where T : class
{
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(T entity, CancellationToken ct = default);
    Task DeleteAsync(T entity, CancellationToken ct = default);
}

public interface ICounterService
{
    Task<string> GetNextNumberAsync(string counterType, CancellationToken ct = default);
    Task<string> GetFormattedNumberAsync(string counterType, string prefix, int currentValue, int padding = 5);
}

public interface IStockService
{
    Task<bool> AdjustStockAsync(Guid stockItemId, int quantity, StockMovementType type, string? reference = null, CancellationToken ct = default);
    Task<bool> CheckStockAvailabilityAsync(Guid stockItemId, int quantity, CancellationToken ct = default);
    Task<IReadOnlyList<StockAlertDto>> GetStockAlertsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ExpiryAlertDto>> GetExpiryAlertsAsync(int daysAhead = 30, CancellationToken ct = default);
}

public interface IPdfService
{
    Task<byte[]> GenerateInvoicePdfAsync(Guid invoiceId, CancellationToken ct = default);
    Task<byte[]> GenerateReceiptPdfAsync(Guid paymentId, CancellationToken ct = default);
    Task<byte[]> GeneratePurchaseOrderPdfAsync(Guid purchaseOrderId, CancellationToken ct = default);
}

public interface IBankReconciliationService
{
    Task<IReadOnlyList<BankStatementLineDto>> GetUnreconciledLinesAsync(DateTime fromDate, DateTime toDate, CancellationToken ct = default);
    Task ReconcileAsync(Guid cashMovementId, Guid bankStatementLineId, CancellationToken ct = default);
}

// Forward declarations for DTOs (defined in Feature modules)
public record BankStatementLineDto(Guid Id, DateTime Date, string Description, decimal Amount, string? Reference, bool IsReconciled, Guid? CashMovementId);
