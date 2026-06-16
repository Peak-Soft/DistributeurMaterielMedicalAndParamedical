using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalManager.Infrastructure.Data.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Code).IsRequired().HasMaxLength(20);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.ContactPerson).HasMaxLength(100);
        builder.Property(e => e.Phone).HasMaxLength(30);
        builder.Property(e => e.Email).HasMaxLength(256);
        builder.Property(e => e.Address).HasMaxLength(500);
        builder.Property(e => e.TaxId).HasMaxLength(50);
        builder.Property(e => e.PaymentTerms).IsRequired();
        builder.Property(e => e.Notes).HasMaxLength(1000);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        builder.HasIndex(e => e.Email);
        builder.HasIndex(e => new { e.TenantId, e.IsActive });
        builder.HasIndex(e => e.IsDeleted);
    }
}

public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.ToTable("PurchaseOrders");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.OrderNumber).IsRequired().HasMaxLength(20);
        builder.Property(e => e.SupplierId).IsRequired();
        builder.Property(e => e.Date).IsRequired();
        builder.Property(e => e.ExpectedDeliveryDate).IsRequired();
        builder.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.SubTotal).HasPrecision(18, 4);
        builder.Property(e => e.TaxAmount).HasPrecision(18, 4);
        builder.Property(e => e.Total).HasPrecision(18, 4);
        builder.Property(e => e.Notes).HasMaxLength(2000);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.OrderNumber).IsUnique();
        builder.HasIndex(e => new { e.SupplierId, e.Date });
        builder.HasIndex(e => new { e.TenantId, e.Status });
        builder.HasIndex(e => new { e.TenantId, e.Date, e.Status });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasOne(e => e.Supplier)
            .WithMany(s => s.PurchaseOrders)
            .HasForeignKey(e => e.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Lines)
            .WithOne(l => l.PurchaseOrder)
            .HasForeignKey(e => e.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Receipts)
            .WithOne(r => r.PurchaseOrder)
            .HasForeignKey(e => e.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PurchaseOrderLineConfiguration : IEntityTypeConfiguration<PurchaseOrderLine>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderLine> builder)
    {
        builder.ToTable("PurchaseOrderLines");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.PurchaseOrderId).IsRequired();
        builder.Property(e => e.StockItemId).IsRequired();
        builder.Property(e => e.Quantity).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.OrderedQuantity).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.ReceivedQuantity).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.UnitPrice).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.VatRate).HasPrecision(5, 4).IsRequired();
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.PurchaseOrderId);
        builder.HasIndex(e => e.StockItemId);

        // Relationships
        builder.HasOne(e => e.StockItem)
            .WithMany()
            .HasForeignKey(e => e.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PurchaseReceiptConfiguration : IEntityTypeConfiguration<PurchaseReceipt>
{
    public void Configure(EntityTypeBuilder<PurchaseReceipt> builder)
    {
        builder.ToTable("PurchaseReceipts");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.ReceiptNumber).IsRequired().HasMaxLength(20);
        builder.Property(e => e.PurchaseOrderId).IsRequired();
        builder.Property(e => e.Date).IsRequired();
        builder.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.ReceiptNumber).IsUnique();
        builder.HasIndex(e => new { e.PurchaseOrderId, e.Date });
        builder.HasIndex(e => new { e.TenantId, e.Date });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasMany(e => e.Lines)
            .WithOne(l => l.PurchaseReceipt)
            .HasForeignKey(e => e.PurchaseReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class PurchaseReceiptLineConfiguration : IEntityTypeConfiguration<PurchaseReceiptLine>
{
    public void Configure(EntityTypeBuilder<PurchaseReceiptLine> builder)
    {
        builder.ToTable("PurchaseReceiptLines");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.PurchaseReceiptId).IsRequired();
        builder.Property(e => e.StockItemId).IsRequired();
        builder.Property(e => e.LotNumber).IsRequired().HasMaxLength(50);
        builder.Property(e => e.ExpirationDate).IsRequired();
        builder.Property(e => e.Quantity).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.UnitPrice).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.PurchaseReceiptId);
        builder.HasIndex(e => e.StockItemId);
        builder.HasIndex(e => e.LotNumber);

        // Relationships
        builder.HasOne(e => e.StockItem)
            .WithMany()
            .HasForeignKey(e => e.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
