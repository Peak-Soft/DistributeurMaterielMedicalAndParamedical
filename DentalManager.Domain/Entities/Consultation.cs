using DentalManager.Domain.Enums;

namespace DentalManager.Domain.Entities;

public class Consultation : BaseEntity, IAggregateRoot, ISoftDeletable
{
    public string ConsultationNumber { get; set; } = null!;
    public Guid PatientId { get; set; }
    public Guid? AppointmentId { get; set; }
    public Guid DentistId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? ChiefComplaint { get; set; }
    public string? Diagnosis { get; set; }
    public string? TreatmentPlan { get; set; }
    public string? Notes { get; set; }
    public ConsultationStatus Status { get; set; } = ConsultationStatus.InProgress;
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public Patient Patient { get; set; } = null!;
    public Appointment? Appointment { get; set; }
    public User Dentist { get; set; } = null!;
    
    public ICollection<Act> Acts { get; set; } = new List<Act>();
}
