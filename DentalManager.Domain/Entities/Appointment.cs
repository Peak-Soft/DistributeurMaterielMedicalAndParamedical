using DentalManager.Domain.Enums;
using DentalManager.Domain.Events;

namespace DentalManager.Domain.Entities;

public class Appointment : BaseEntity, IAggregateRoot, ISoftDeletable
{
    public Guid PatientId { get; private set; }
    public Guid? DentistId { get; private set; }
    public DateTime ScheduledDateTime { get; private set; }
    public DateTime EndDateTime { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public string? Reason { get; private set; }
    public string? Notes { get; private set; }
    public int DurationMinutes { get; private set; }
    public bool ReminderSent { get; private set; }
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public Patient Patient { get; private set; } = null!;
    public User? Dentist { get; private set; }
    
    public static Appointment Create(
        Guid patientId,
        DateTime scheduledDateTime,
        int durationMinutes,
        string? reason = null,
        Guid? dentistId = null,
        string? notes = null)
    {
        if (durationMinutes <= 0)
            throw new ArgumentException("Duration must be positive", nameof(durationMinutes));
        
        if (scheduledDateTime < DateTime.UtcNow)
            throw new ArgumentException("Cannot schedule appointment in the past", nameof(scheduledDateTime));
        
        var appointment = new Appointment
        {
            PatientId = patientId,
            ScheduledDateTime = scheduledDateTime,
            EndDateTime = scheduledDateTime.AddMinutes(durationMinutes),
            DurationMinutes = durationMinutes,
            Status = AppointmentStatus.Scheduled,
            Reason = reason?.Trim(),
            Notes = notes?.Trim(),
            DentistId = dentistId
        };
        
        appointment.AddDomainEvent(new AppointmentCreatedEvent(appointment));
        return appointment;
    }
    
    public void Reschedule(DateTime newDateTime, int newDurationMinutes)
    {
        if (Status == AppointmentStatus.Completed || Status == AppointmentStatus.Cancelled)
            throw new InvalidOperationException("Cannot reschedule completed or cancelled appointment");
        
        ScheduledDateTime = newDateTime;
        EndDateTime = newDateTime.AddMinutes(newDurationMinutes);
        DurationMinutes = newDurationMinutes;
        ReminderSent = false;
        
        AddDomainEvent(new AppointmentRescheduledEvent(this));
    }
    
    public void Confirm()
    {
        if (Status != AppointmentStatus.Scheduled)
            throw new InvalidOperationException("Can only confirm scheduled appointments");
        
        Status = AppointmentStatus.Confirmed;
        AddDomainEvent(new AppointmentConfirmedEvent(this));
    }
    
    public void Start()
    {
        if (Status != AppointmentStatus.Confirmed && Status != AppointmentStatus.Scheduled)
            throw new InvalidOperationException("Can only start confirmed or scheduled appointments");
        
        Status = AppointmentStatus.InProgress;
    }
    
    public void Complete(string? notes = null)
    {
        if (Status != AppointmentStatus.InProgress)
            throw new InvalidOperationException("Can only complete appointments in progress");
        
        Status = AppointmentStatus.Completed;
        if (!string.IsNullOrWhiteSpace(notes))
            Notes = notes;
        
        AddDomainEvent(new AppointmentCompletedEvent(this));
    }
    
    public void Cancel(string reason)
    {
        if (Status == AppointmentStatus.Completed)
            throw new InvalidOperationException("Cannot cancel completed appointments");
        
        Status = AppointmentStatus.Cancelled;
        Notes = $"Cancelled: {reason}. Previous notes: {Notes}";
        
        AddDomainEvent(new AppointmentCancelledEvent(this));
    }
    
    public void MarkNoShow()
    {
        if (Status != AppointmentStatus.Scheduled && Status != AppointmentStatus.Confirmed)
            throw new InvalidOperationException("Can only mark no-show for scheduled or confirmed appointments");
        
        Status = AppointmentStatus.NoShow;
        AddDomainEvent(new AppointmentNoShowEvent(this));
    }
    
    public void MarkReminderSent()
    {
        ReminderSent = true;
    }
    
    public void AssignDentist(Guid dentistId)
    {
        DentistId = dentistId;
        AddDomainEvent(new AppointmentDentistAssignedEvent(this));
    }
}