using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalManager.Infrastructure.Data.Configurations;

public class MeasurementUnitConfiguration : IEntityTypeConfiguration<MeasurementUnit>
{
    public void Configure(EntityTypeBuilder<MeasurementUnit> builder)
    {
        builder.ToTable("MeasurementUnits");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Symbol).HasMaxLength(10);
        builder.Property(x => x.Description).HasMaxLength(255);

        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.TenantId);

        builder.HasMany(x => x.StockItems)
            .WithOne(x => x.Unit)
            .HasForeignKey(x => x.UnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PackagingConfiguration : IEntityTypeConfiguration<Packaging>
{
    public void Configure(EntityTypeBuilder<Packaging> builder)
    {
        builder.ToTable("Packagings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(255);

        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.TenantId);

        builder.HasMany(x => x.StockItems)
            .WithOne(x => x.Packaging)
            .HasForeignKey(x => x.PackagingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Type).HasMaxLength(20).HasDefaultValue("Particulier");
        builder.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LastName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.CompanyName).HasMaxLength(200);
        builder.Property(x => x.Ice).HasMaxLength(30);
        builder.Property(x => x.Rc).HasMaxLength(30);
        builder.Property(x => x.If).HasMaxLength(20);
        builder.Property(x => x.Cin).HasMaxLength(20);
        builder.Property(x => x.Phone).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.Country).HasMaxLength(100);
        builder.Property(x => x.Notes).HasMaxLength(1000);
        builder.Property(x => x.InsuranceName).HasMaxLength(200);
        builder.Property(x => x.InsurancePolicyNumber).HasMaxLength(50);

        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => x.Phone);
        builder.HasIndex(x => x.Email);
    }
}

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.ToTable("Currencies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).IsRequired().HasMaxLength(10);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Symbol).HasMaxLength(10);
        builder.Property(x => x.IsoCode).HasMaxLength(10);

        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.TenantId);
    }
}

public class VatRateConfiguration : IEntityTypeConfiguration<VatRate>
{
    public void Configure(EntityTypeBuilder<VatRate> builder)
    {
        builder.ToTable("VatRates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Rate).HasPrecision(5, 4);
        builder.Property(x => x.Description).HasMaxLength(255);

        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.TenantId);
    }
}

public class FiscalYearConfiguration : IEntityTypeConfiguration<FiscalYear>
{
    public void Configure(EntityTypeBuilder<FiscalYear> builder)
    {
        builder.ToTable("FiscalYears");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status).HasMaxLength(20);
        builder.Property(x => x.ClosingNotes).HasMaxLength(1000);

        builder.HasIndex(x => new { x.Year, x.TenantId }).IsUnique();

        builder.Property(x => x.TotalRevenue).HasPrecision(18, 2);
        builder.Property(x => x.TotalExpenses).HasPrecision(18, 2);
    }
}

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.TradeName).HasMaxLength(200);
        builder.Property(x => x.Ice).HasMaxLength(30);
        builder.Property(x => x.Rc).HasMaxLength(30);
        builder.Property(x => x.If).HasMaxLength(20);
        builder.Property(x => x.Patent).HasMaxLength(30);
        builder.Property(x => x.Cnss).HasMaxLength(20);
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.Fax).HasMaxLength(20);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.Website).HasMaxLength(200);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.Country).HasMaxLength(100);
        builder.Property(x => x.LogoPath).HasMaxLength(500);
        builder.Property(x => x.StampPath).HasMaxLength(500);

        builder.HasIndex(x => x.TenantId);

        builder.HasOne(x => x.BaseCurrency)
            .WithMany()
            .HasForeignKey(x => x.BaseCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    public void Configure(EntityTypeBuilder<Setting> builder)
    {
        builder.ToTable("Settings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Key).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Value).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.Category).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(255);
        builder.Property(x => x.DataType).HasMaxLength(20).HasDefaultValue("string");

        builder.HasIndex(x => new { x.Key, x.TenantId }).IsUnique();
        builder.HasIndex(x => x.Category);
    }
}