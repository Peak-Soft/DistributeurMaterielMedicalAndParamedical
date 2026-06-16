using DentalManager.Domain.Enums;
using DentalManager.Domain.Events;

namespace DentalManager.Domain.Entities;

public class Invoice : BaseEntity, IAggregateRoot, ISoftDeletable
{
    public string InvoiceNumber { get; set; } = null!;
    public Guid PatientId { get; set; }
    public Guid? ConsultationId { get; set; }
    public DateTime Date { get; set; }
    public DateTime DueDate { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;
    public decimal SubTotal { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal BalanceDue => Total - AmountPaid;
    public string? Notes { get; set; }
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public Patient Patient { get; set; } = null!;
    public Consultation? Consultation { get; set; }
    public ICollection<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    
    public void CalculateTotals()
    {
        SubTotal = Lines.Sum(l => l.Total);
        DiscountAmount = SubTotal * DiscountPercent;
        var afterDiscount = SubTotal - DiscountAmount;
        TaxAmount = Lines.Sum(l => l.TotalWithVat - l.Total);
        Total = afterDiscount + TaxAmount;
    }
}

public class InvoiceLine
{
    public Guid Id { get; set; }
    public Guid InvoiceId { get; set; }
    public Guid? StockItemId { get; set; }
    public Guid? ActId { get; set; }
    public string Description { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal VatRate { get; set; } = 0.20m;
    public decimal Total => Quantity * UnitPrice;
    public decimal TotalWithVat => Total * (1 + VatRate);
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public Invoice Invoice { get; set; } = null!;
    public StockItem? StockItem { get; set; }
    public Act? Act { get; set; }
}

public class Payment : BaseEntity, ISoftDeletable
{
    public string PaymentNumber { get; set; } = null!;
    public Guid InvoiceId { get; set; }
    public Guid PatientId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTime Date { get; set; }
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public Invoice Invoice { get; set; } = null!;
}
