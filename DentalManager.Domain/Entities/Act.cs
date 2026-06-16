namespace DentalManager.Domain.Entities;

public class Act : BaseEntity, ISoftDeletable
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Guid CategoryId { get; set; }
    public Guid? ConsultationId { get; set; }
    public decimal DefaultPrice { get; set; }
    public decimal VatRate { get; set; } = 0.20m;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Guid TenantId { get; set; }

    // Navigation
    public ActCategory Category { get; set; } = null!;
    public Consultation? Consultation { get; set; }
    public ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();
}

public class ActCategory : BaseEntity, ISoftDeletable
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? Color { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    // Tenant
    public Guid TenantId { get; set; }

    // Navigation
    public ICollection<Act> Acts { get; set; } = new List<Act>();
}

// InvoiceLine and Payment are in InvoiceLine.cs
