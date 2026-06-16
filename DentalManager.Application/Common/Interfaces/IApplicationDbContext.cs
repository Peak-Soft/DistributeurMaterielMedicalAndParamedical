using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    // Patients
    DbSet<Patient> Patients { get; }
    
    // Appointments
    DbSet<Appointment> Appointments { get; }
    
    // Consultations
    DbSet<Consultation> Consultations { get; }
    
    // Invoices
    DbSet<Invoice> Invoices { get; }
    DbSet<InvoiceLine> InvoiceLines { get; }
    DbSet<Payment> Payments { get; }
    
    // Stock
    DbSet<StockItem> StockItems { get; }
    DbSet<StockBatch> StockBatches { get; }
    DbSet<StockMovement> StockMovements { get; }
    DbSet<StockCategory> StockCategories { get; }
    
    // Purchases
    DbSet<Supplier> Suppliers { get; }
    DbSet<PurchaseOrder> PurchaseOrders { get; }
    DbSet<PurchaseOrderLine> PurchaseOrderLines { get; }
    DbSet<PurchaseReceipt> PurchaseReceipts { get; }
    DbSet<PurchaseReceiptLine> PurchaseReceiptLines { get; }
    
    // Treasury
    DbSet<CashMovement> CashMovements { get; }
    DbSet<ExpenseCategory> ExpenseCategories { get; }
    DbSet<BankAccount> BankAccounts { get; }
    DbSet<BankStatementLine> BankStatementLines { get; }
    
    // Master Data
    DbSet<Act> Acts { get; }
    DbSet<ActCategory> ActCategories { get; }
    DbSet<MeasurementUnit> MeasurementUnits { get; }
    DbSet<Packaging> Packagings { get; }
    DbSet<Client> Clients { get; }
    DbSet<Currency> Currencies { get; }
    DbSet<VatRate> VatRates { get; }
    DbSet<FiscalYear> FiscalYears { get; }
    DbSet<Company> Companies { get; }
    DbSet<Setting> Settings { get; }

    // Users
    DbSet<User> Users { get; }
    
    // Counters
    DbSet<Counter> Counters { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(string userId, CancellationToken cancellationToken = default);
}

public interface ICurrentUserService
{
    Guid UserId { get; }
    string? UserName { get; }
    Guid? TenantId { get; }
    bool IsAuthenticated { get; }
    IEnumerable<string> Roles { get; }
}

public interface IDateTimeService
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
}

public interface ICurrentTenantService
{
    Guid TenantId { get; }
    void SetTenantId(Guid tenantId);
}
