using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalManager.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Username).IsRequired().HasMaxLength(100);
        builder.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.LastName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(256);
        builder.Property(e => e.PasswordHash).HasMaxLength(500);
        builder.Property(e => e.Role).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.Username).IsUnique();
        builder.HasIndex(e => e.Email).IsUnique();
        builder.HasIndex(e => new { e.TenantId, e.Role });
        builder.HasIndex(e => e.IsDeleted);

        // HasQueryFilter already applied in DbContext for User
    }
}

public class ActConfiguration : IEntityTypeConfiguration<Act>
{
    public void Configure(EntityTypeBuilder<Act> builder)
    {
        builder.ToTable("Acts");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Code).IsRequired().HasMaxLength(20);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.CategoryId).IsRequired();
        builder.Property(e => e.DefaultPrice).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.VatRate).HasPrecision(5, 4).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(1000);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        builder.HasIndex(e => new { e.CategoryId, e.IsActive });
        builder.HasIndex(e => new { e.TenantId, e.IsDeleted });
    }
}

public class ActCategoryConfiguration : IEntityTypeConfiguration<ActCategory>
{
    public void Configure(EntityTypeBuilder<ActCategory> builder)
    {
        builder.ToTable("ActCategories");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Code).IsRequired().HasMaxLength(20);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.Color).HasMaxLength(10);
        builder.Property(e => e.DisplayOrder).IsRequired();
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        builder.HasIndex(e => new { e.TenantId, e.DisplayOrder });
        builder.HasIndex(e => new { e.TenantId, e.IsActive });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasMany(e => e.Acts)
            .WithOne(a => a.Category)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class CounterConfiguration : IEntityTypeConfiguration<Counter>
{
    public void Configure(EntityTypeBuilder<Counter> builder)
    {
        builder.ToTable("Counters");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Type).IsRequired().HasMaxLength(20);
        builder.Property(e => e.Prefix).IsRequired().HasMaxLength(10);
        builder.Property(e => e.CurrentValue).IsRequired();
        builder.Property(e => e.Padding).IsRequired();
        builder.Property(e => e.Year).IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.Type, e.Year }).IsUnique();
    }
}
