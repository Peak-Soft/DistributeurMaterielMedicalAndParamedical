using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalManager.Infrastructure.Data.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(20);
        builder.Property(e => e.PatientId).IsRequired();
        builder.Property(e => e.Date).IsRequired();
        builder.Property(e => e.DueDate).IsRequired();
        builder.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.SubTotal).HasPrecision(18, 4);
        builder.Property(e => e.DiscountPercent).HasPrecision(5, 2);
        builder.Property(e => e.DiscountAmount).HasPrecision(18, 4);
        builder.Property(e => e.TaxAmount).HasPrecision(18, 4);
        builder.Property(e => e.Total).HasPrecision(18, 4);
        builder.Property(e => e.AmountPaid).HasPrecision(18, 4);
        builder.Property(e => e.Notes).HasMaxLength(2000);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.InvoiceNumber).IsUnique();
        builder.HasIndex(e => new { e.PatientId, e.Date });
        builder.HasIndex(e => new { e.TenantId, e.Status });
        builder.HasIndex(e => e.DueDate);
        builder.HasIndex(e => new { e.TenantId, e.Date, e.Status });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasOne(e => e.Patient)
            .WithMany(p => p.Invoices)
            .HasForeignKey(e => e.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Lines)
            .WithOne(l => l.Invoice)
            .HasForeignKey(e => e.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Payments)
            .WithOne(p => p.Invoice)
            .HasForeignKey(e => e.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class InvoiceLineConfiguration : IEntityTypeConfiguration<InvoiceLine>
{
    public void Configure(EntityTypeBuilder<InvoiceLine> builder)
    {
        builder.ToTable("InvoiceLines");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.InvoiceId).IsRequired();
        builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Quantity).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.UnitPrice).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.VatRate).HasPrecision(5, 4).IsRequired();
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.InvoiceId);
        builder.HasIndex(e => e.StockItemId);
        builder.HasIndex(e => e.ActId);

        // Relationships
        builder.HasOne(e => e.StockItem)
            .WithMany(s => s.InvoiceLines)
            .HasForeignKey(e => e.StockItemId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.Act)
            .WithMany(a => a.InvoiceLines)
            .HasForeignKey(e => e.ActId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.PaymentNumber).IsRequired().HasMaxLength(20);
        builder.Property(e => e.InvoiceId).IsRequired();
        builder.Property(e => e.PatientId).IsRequired();
        builder.Property(e => e.Amount).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.PaymentMethod).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.Reference).HasMaxLength(100);
        builder.Property(e => e.Notes).HasMaxLength(500);
        builder.Property(e => e.Date).IsRequired();
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.PaymentNumber).IsUnique();
        builder.HasIndex(e => new { e.InvoiceId, e.Date });
        builder.HasIndex(e => new { e.PatientId, e.Date });
        builder.HasIndex(e => new { e.TenantId, e.Date });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasOne(e => e.Invoice)
            .WithMany(i => i.Payments)
            .HasForeignKey(e => e.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
