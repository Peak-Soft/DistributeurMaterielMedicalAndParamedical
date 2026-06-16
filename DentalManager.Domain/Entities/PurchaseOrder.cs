using DentalManager.Domain.Enums;

namespace DentalManager.Domain.Entities;

public class Supplier : BaseEntity, ISoftDeletable
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? TaxId { get; set; }
    public int PaymentTerms { get; set; } = 30;
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}

public class PurchaseOrder : BaseEntity, ISoftDeletable
{
    public string OrderNumber { get; set; } = null!;
    public Guid SupplierId { get; set; }
    public DateTime Date { get; set; }
    public DateTime ExpectedDeliveryDate { get; set; }
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
    public string? Notes { get; set; }
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public Supplier Supplier { get; set; } = null!;
    public ICollection<PurchaseOrderLine> Lines { get; set; } = new List<PurchaseOrderLine>();
    public ICollection<PurchaseReceipt> Receipts { get; set; } = new List<PurchaseReceipt>();
}

public class PurchaseOrderLine
{
    public Guid Id { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public Guid StockItemId { get; set; }
    public decimal Quantity { get; set; }
    public decimal OrderedQuantity { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal VatRate { get; set; } = 0.20m;
    public decimal TotalPrice => Quantity * UnitPrice;
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public StockItem StockItem { get; set; } = null!;
}

public class PurchaseReceipt : BaseEntity, ISoftDeletable
{
    public string ReceiptNumber { get; set; } = null!;
    public Guid PurchaseOrderId { get; set; }
    public DateTime Date { get; set; }
    public ReceiptStatus Status { get; set; } = ReceiptStatus.Pending;
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public ICollection<PurchaseReceiptLine> Lines { get; set; } = new List<PurchaseReceiptLine>();
}

public class PurchaseReceiptLine
{
    public Guid Id { get; set; }
    public Guid PurchaseReceiptId { get; set; }
    public Guid StockItemId { get; set; }
    public string LotNumber { get; set; } = null!;
    public DateTime ExpirationDate { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public PurchaseReceipt PurchaseReceipt { get; set; } = null!;
    public StockItem StockItem { get; set; } = null!;
}
