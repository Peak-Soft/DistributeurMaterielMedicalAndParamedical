using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalManager.Infrastructure.Data.Configurations;

public class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("StockItems");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Code).IsRequired().HasMaxLength(30);
        builder.Property(e => e.Barcode).HasMaxLength(50);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(1000);
        builder.Property(e => e.CategoryId).IsRequired();
        builder.Property(e => e.UnitId).IsRequired();
        builder.Property(e => e.PurchasePrice).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.SellingPrice).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.CurrentStock).IsRequired();
        builder.Property(e => e.ReorderLevel).IsRequired();
        builder.Property(e => e.MinStockLevel).IsRequired();
        builder.Property(e => e.MaxStockLevel).IsRequired();
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.Code).IsUnique();
        builder.HasIndex(e => e.Barcode);
        builder.HasIndex(e => new { e.CategoryId, e.IsActive });
        builder.HasIndex(e => new { e.TenantId, e.CurrentStock, e.IsActive });
        builder.HasIndex(e => new { e.TenantId, e.IsDeleted });
        builder.HasIndex(e => e.Name);

        // Relationships
        builder.HasOne(e => e.Category)
            .WithMany(c => c.StockItems)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Unit)
            .WithMany(u => u.StockItems)
            .HasForeignKey(e => e.UnitId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Packaging)
            .WithMany(p => p.StockItems)
            .HasForeignKey(e => e.PackagingId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.VatRate)
            .WithMany(v => v.StockItems)
            .HasForeignKey(e => e.VatRateId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.Batches)
            .WithOne(b => b.StockItem)
            .HasForeignKey(e => e.StockItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Movements)
            .WithOne(m => m.StockItem)
            .HasForeignKey(e => e.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class StockBatchConfiguration : IEntityTypeConfiguration<StockBatch>
{
    public void Configure(EntityTypeBuilder<StockBatch> builder)
    {
        builder.ToTable("StockBatches");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.StockItemId).IsRequired();
        builder.Property(e => e.LotNumber).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Quantity).IsRequired();
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.StockItemId, e.LotNumber }).IsUnique();
        builder.HasIndex(e => e.ExpirationDate);
        builder.HasIndex(e => new { e.TenantId, e.IsDeleted });

        // Ignore computed
        builder.Ignore(e => e.IsExpired);
    }
}

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.StockItemId).IsRequired();
        builder.Property(e => e.MovementType).IsRequired().HasConversion<string>().HasMaxLength(30);
        builder.Property(e => e.Quantity).IsRequired();
        builder.Property(e => e.LotNumber).HasMaxLength(50);
        builder.Property(e => e.Reference).HasMaxLength(100);
        builder.Property(e => e.UnitPrice).HasPrecision(18, 4);
        builder.Property(e => e.Notes).HasMaxLength(500);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.StockItemId, e.MovementType, e.CreatedAt });
        builder.HasIndex(e => e.Reference);
        builder.HasIndex(e => new { e.TenantId, e.CreatedAt });
        builder.HasIndex(e => e.IsDeleted);
    }
}

public class StockCategoryConfiguration : IEntityTypeConfiguration<StockCategory>
{
    public void Configure(EntityTypeBuilder<StockCategory> builder)
    {
        builder.ToTable("StockCategories");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Code).IsRequired().HasMaxLength(20);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.Color).HasMaxLength(10);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        builder.HasIndex(e => new { e.TenantId, e.IsDeleted });
    }
}
