using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalManager.Infrastructure.Data.Configurations;

public class ConsultationConfiguration : IEntityTypeConfiguration<Consultation>
{
    public void Configure(EntityTypeBuilder<Consultation> builder)
    {
        builder.ToTable("Consultations");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.ConsultationNumber).IsRequired().HasMaxLength(20);
        builder.Property(e => e.PatientId).IsRequired();
        builder.Property(e => e.DentistId).IsRequired();
        builder.Property(e => e.StartTime).IsRequired();
        builder.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.ChiefComplaint).HasMaxLength(1000);
        builder.Property(e => e.Diagnosis).HasMaxLength(2000);
        builder.Property(e => e.TreatmentPlan).HasMaxLength(4000);
        builder.Property(e => e.Notes).HasMaxLength(4000);
        builder.Property(e => e.TenantId).IsRequired();

        // Indexes
        builder.HasIndex(e => e.ConsultationNumber).IsUnique();
        builder.HasIndex(e => new { e.PatientId, e.StartTime });
        builder.HasIndex(e => new { e.DentistId, e.StartTime });
        builder.HasIndex(e => e.IsDeleted);

        // Relationships
        builder.HasOne(e => e.Patient)
            .WithMany(p => p.Consultations)
            .HasForeignKey(e => e.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Appointment)
            .WithMany()
            .HasForeignKey(e => e.AppointmentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.Dentist)
            .WithMany()
            .HasForeignKey(e => e.DentistId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Acts)
            .WithOne(a => a.Consultation)
            .HasForeignKey(e => e.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
