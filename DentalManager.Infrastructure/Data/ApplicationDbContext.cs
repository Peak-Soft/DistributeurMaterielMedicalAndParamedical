using DentalManager.Application.Common.Interfaces;
using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace DentalManager.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICurrentTenantService _currentTenant;
    private readonly IDateTimeService _dateTime;
    
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Consultation> Consultations => Set<Consultation>();
    public DbSet<Act> Acts => Set<Act>();
    public DbSet<ActCategory> ActCategories => Set<ActCategory>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<StockBatch> StockBatches => Set<StockBatch>();
    public DbSet<StockCategory> StockCategories => Set<StockCategory>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();
    public DbSet<PurchaseReceipt> PurchaseReceipts => Set<PurchaseReceipt>();
    public DbSet<PurchaseReceiptLine> PurchaseReceiptLines => Set<PurchaseReceiptLine>();
    public DbSet<CashMovement> CashMovements => Set<CashMovement>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<BankStatementLine> BankStatementLines => Set<BankStatementLine>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Counter> Counters => Set<Counter>();
    
    public Guid? TenantId { get; set; }
    
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService currentUser,
        ICurrentTenantService currentTenant,
        IDateTimeService dateTime) : base(options)
    {
        _currentUser = currentUser;
        _currentTenant = currentTenant;
        _dateTime = dateTime;
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });
        
        // Global query filters for soft delete and multi-tenant
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType) && entityType.ClrType != typeof(User))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
                var comparison = Expression.Equal(property, Expression.Constant(false));
                var lambda = Expression.Lambda(comparison, parameter);
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
            
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var tenantIdParam = Expression.Parameter(entityType.ClrType, "e");
                var tenantIdProperty = Expression.Property(tenantIdParam, nameof(ITenantEntity.TenantId));
                var tenantIdValue = Expression.Constant(_currentTenant.TenantId);
                var tenantComparison = Expression.Equal(tenantIdProperty, tenantIdValue);
                var tenantLambda = Expression.Lambda(tenantComparison, tenantIdParam);
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(tenantLambda);
            }
        }
        
        base.OnModelCreating(modelBuilder);
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAudit();
        return await base.SaveChangesAsync(cancellationToken);
    }
    
    public async Task<int> SaveChangesAsync(string userId, CancellationToken cancellationToken = default)
    {
        ApplyAudit(userId);
        return await base.SaveChangesAsync(cancellationToken);
    }
    
    private void ApplyAudit(string? userId = null)
    {
        var user = userId ?? _currentUser.UserId.ToString();
        
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedBy = user;
                    entry.Entity.CreatedAt = _dateTime.UtcNow;
                    
                    if (entry.Entity is ITenantEntity tenantEntity)
                    {
                        tenantEntity.TenantId = _currentTenant.TenantId;
                    }
                    break;
                    
                case EntityState.Modified:
                    entry.Entity.ModifiedBy = user;
                    entry.Entity.ModifiedAt = _dateTime.UtcNow;
                    break;
            }
        }
        
        // Handle soft delete
        foreach (var entry in ChangeTracker.Entries<ISoftDeletable>())
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedBy = user;
                entry.Entity.DeletedAt = _dateTime.UtcNow;
                entry.State = EntityState.Modified;
            }
        }
    }
}