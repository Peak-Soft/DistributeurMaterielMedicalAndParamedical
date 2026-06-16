using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalManager.Infrastructure.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.PatientId).IsRequired();
        builder.Property(e => e.ScheduledDateTime).IsRequired();
        builder.Property(e => e.EndDateTime).IsRequired();
        builder.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.DurationMinutes).IsRequired();
        builder.Property(e => e.Reason).HasMaxLength(500);
        builder.Property(e => e.Notes).HasMaxLength(2000);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.ScheduledDateTime);
        builder.HasIndex(e => new { e.PatientId, e.ScheduledDateTime });
        builder.HasIndex(e => new { e.TenantId, e.Status, e.ScheduledDateTime });
        builder.HasIndex(e => new { e.DentistId, e.ScheduledDateTime });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasOne(e => e.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(e => e.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Dentist)
            .WithMany()
            .HasForeignKey(e => e.DentistId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
