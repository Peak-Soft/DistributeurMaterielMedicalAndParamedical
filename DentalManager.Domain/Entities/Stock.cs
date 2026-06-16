using DentalManager.Domain.Enums;

namespace DentalManager.Domain.Entities;

public class StockItem : BaseEntity, ISoftDeletable
{
    public string Code { get; set; } = null!;
    public string? Barcode { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public Guid UnitId { get; set; }                    // Unité de mesure
    public Guid? PackagingId { get; set; }              // Conditionnement
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public Guid? VatRateId { get; set; }               // TVA
    public int CurrentStock { get; set; }
    public int ReorderLevel { get; set; }
    public int MinStockLevel { get; set; }
    public int MaxStockLevel { get; set; }
    public bool RequiresPrescription { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public StockCategory Category { get; set; } = null!;
    public MeasurementUnit Unit { get; set; } = null!;
    public Packaging? Packaging { get; set; }
    public VatRate? VatRate { get; set; }
    public ICollection<StockBatch> Batches { get; set; } = new List<StockBatch>();
    public ICollection<StockMovement> Movements { get; set; } = new List<StockMovement>();
    public ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();
}

public class StockBatch : BaseEntity, ISoftDeletable
{
    public Guid StockItemId { get; set; }
    public string LotNumber { get; set; } = null!;
    public DateTime? ManufacturingDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public int Quantity { get; set; }
    public bool IsExpired => DateTime.Now > ExpirationDate;
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public StockItem StockItem { get; set; } = null!;
}

public class StockMovement : BaseEntity, ISoftDeletable
{
    public Guid StockItemId { get; set; }
    public StockMovementType MovementType { get; set; }
    public int Quantity { get; set; }
    public string? LotNumber { get; set; }
    public string? Reference { get; set; }
    public decimal? UnitPrice { get; set; }
    public string? Notes { get; set; }
    
    // Audit
    public new string? CreatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public StockItem StockItem { get; set; } = null!;
}

public class StockCategory : BaseEntity, ISoftDeletable
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? Color { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
