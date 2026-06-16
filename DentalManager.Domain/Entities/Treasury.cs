using DentalManager.Domain.Enums;

namespace DentalManager.Domain.Entities;

public class CashMovement : BaseEntity, ISoftDeletable
{
    public string MovementNumber { get; set; } = null!;
    public DateTime Date { get; set; }
    public CashMovementType MovementType { get; set; }
    public string Category { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? Reference { get; set; }
    public string? Description { get; set; }
    public bool IsReconciled { get; set; }
    public DateTime? ReconciledAt { get; set; }
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public Guid? PaymentId { get; set; }
    public Payment? Payment { get; set; }
    public Guid? BankStatementLineId { get; set; }
}

public class ExpenseCategory : BaseEntity, ISoftDeletable
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
}

public class BankAccount : BaseEntity, ISoftDeletable
{
    public string Name { get; set; } = null!;
    public string? AccountNumber { get; set; }
    public string? BankName { get; set; }
    public decimal Balance { get; set; }
    public bool IsDefault { get; set; }
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public ICollection<BankStatementLine> StatementLines { get; set; } = new List<BankStatementLine>();
}

public class BankStatementLine
{
    public Guid Id { get; set; }
    public Guid BankAccountId { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public bool IsReconciled { get; set; }
    public Guid? CashMovementId { get; set; }
    
    // Navigation
    public BankAccount BankAccount { get; set; } = null!;
}

public enum CashMovementType
{
    Income = 1,
    Expense = 2
}
