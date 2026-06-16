using DentalManager.Domain.Entities;

namespace DentalManager.Domain.Events;

// Patient Events
public record PatientCreatedEvent(Patient Patient) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record PatientUpdatedEvent(Patient Patient) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record PatientDeletedEvent(Patient Patient) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record PatientContactInfoUpdatedEvent(Patient Patient) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

// Appointment Events
public record AppointmentCreatedEvent(Appointment Appointment) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record AppointmentRescheduledEvent(Appointment Appointment) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record AppointmentConfirmedEvent(Appointment Appointment) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record AppointmentCompletedEvent(Appointment Appointment) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record AppointmentCancelledEvent(Appointment Appointment) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record AppointmentNoShowEvent(Appointment Appointment) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record AppointmentDentistAssignedEvent(Appointment Appointment) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

// Invoice Events
public record InvoiceIssuedEvent(Invoice Invoice) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record InvoiceCancelledEvent(Invoice Invoice) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record PaymentReceivedEvent(Invoice Invoice, Payment Payment) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

// Stock Events
public record LowStockAlertEvent(Guid StockItemId, string ItemName, int CurrentQuantity, int MinimumQuantity) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record StockExpiringEvent(Guid StockItemId, string ItemName, DateTime ExpiryDate) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}