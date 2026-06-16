using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalManager.Infrastructure.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.PatientNumber).IsRequired().HasMaxLength(20);
        builder.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.LastName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.DateOfBirth).IsRequired();
        builder.Property(e => e.Gender).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.Phone).HasMaxLength(30);
        builder.Property(e => e.Email).HasMaxLength(256);
        builder.Property(e => e.Address).HasMaxLength(500);
        builder.Property(e => e.EmergencyContact).HasMaxLength(200);
        builder.Property(e => e.EmergencyPhone).HasMaxLength(30);
        builder.Property(e => e.InsuranceNumber).HasMaxLength(50);
        builder.Property(e => e.Notes).HasMaxLength(2000);
        builder.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.PatientNumber).IsUnique();
        builder.HasIndex(e => e.Email);
        builder.HasIndex(e => e.LastName);
        builder.HasIndex(e => new { e.TenantId, e.Status });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasMany(e => e.Appointments)
            .WithOne(a => a.Patient)
            .HasForeignKey(e => e.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Invoices)
            .WithOne(i => i.Patient)
            .HasForeignKey(e => e.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Consultations)
            .WithOne(c => c.Patient)
            .HasForeignKey(e => e.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
