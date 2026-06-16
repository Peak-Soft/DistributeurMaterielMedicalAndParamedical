using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalManager.Infrastructure.Data.Configurations;

public class CashMovementConfiguration : IEntityTypeConfiguration<CashMovement>
{
    public void Configure(EntityTypeBuilder<CashMovement> builder)
    {
        builder.ToTable("CashMovements");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.MovementNumber).IsRequired().HasMaxLength(20);
        builder.Property(e => e.Date).IsRequired();
        builder.Property(e => e.MovementType).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.Category).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Amount).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.PaymentMethod).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.Reference).HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.MovementNumber).IsUnique();
        builder.HasIndex(e => new { e.TenantId, e.Date });
        builder.HasIndex(e => new { e.TenantId, e.MovementType, e.Date });
        builder.HasIndex(e => new { e.TenantId, e.IsReconciled });
        builder.HasIndex(e => new { e.TenantId, e.Category, e.Date });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasOne(e => e.Payment)
            .WithMany()
            .HasForeignKey(e => e.PaymentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategory>
{
    public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
    {
        builder.ToTable("ExpenseCategories");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Code).IsRequired().HasMaxLength(20);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        builder.HasIndex(e => new { e.TenantId, e.IsActive });
        builder.HasIndex(e => e.IsDeleted);
    }
}

public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> builder)
    {
        builder.ToTable("BankAccounts");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
        builder.Property(e => e.AccountNumber).HasMaxLength(50);
        builder.Property(e => e.BankName).HasMaxLength(100);
        builder.Property(e => e.Balance).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.TenantId, e.AccountNumber }).IsUnique();
        builder.HasIndex(e => new { e.TenantId, e.IsDefault });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasMany(e => e.StatementLines)
            .WithOne(s => s.BankAccount)
            .HasForeignKey(e => e.BankAccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class BankStatementLineConfiguration : IEntityTypeConfiguration<BankStatementLine>
{
    public void Configure(EntityTypeBuilder<BankStatementLine> builder)
    {
        builder.ToTable("BankStatementLines");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.BankAccountId).IsRequired();
        builder.Property(e => e.Date).IsRequired();
        builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Amount).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.Reference).HasMaxLength(100);

        // Indexes
        builder.HasIndex(e => new { e.BankAccountId, e.Date });
        builder.HasIndex(e => new { e.BankAccountId, e.IsReconciled });
        builder.HasIndex(e => e.Reference);
    }
}
