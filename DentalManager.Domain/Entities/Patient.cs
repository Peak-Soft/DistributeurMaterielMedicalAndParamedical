using DentalManager.Domain.Enums;
using DentalManager.Domain.Events;

namespace DentalManager.Domain.Entities;

public class Patient : BaseEntity, IAggregateRoot, ISoftDeletable
{
    public string PatientNumber { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? EmergencyContact { get; set; }
    public string? EmergencyPhone { get; set; }
    public string? InsuranceNumber { get; set; }
    public string? Notes { get; set; }
    public DateTime? LastVisitDate { get; set; }
    public PatientStatus Status { get; set; } = PatientStatus.Active;
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    // Navigation
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
    
    // Computed
    public string FullName => $"{FirstName} {LastName}";
    public int Age => CalculateAge();
    
    private int CalculateAge()
    {
        var today = DateTime.Today;
        var age = today.Year - DateOfBirth.Year;
        if (DateOfBirth.Date > today.AddYears(-age)) age--;
        return age;
    }
    
    // Factory
    public static Patient Create(
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        Gender gender,
        string? phone,
        string? email,
        string? address,
        string? notes)
    {
        return new Patient
        {
            PatientNumber = GeneratePatientNumber(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            DateOfBirth = dateOfBirth,
            Gender = gender,
            Phone = phone?.Trim(),
            Email = email?.Trim().ToLowerInvariant(),
            Address = address?.Trim(),
            Notes = notes?.Trim(),
            Status = PatientStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    private static string GeneratePatientNumber()
    {
        return $"P{DateTime.UtcNow:yyyyMMdd}{Random.Shared.Next(1000, 9999)}";
    }
    
    // Domain Methods
    public void UpdatePersonalInfo(string firstName, string lastName, DateTime dateOfBirth, Gender gender)
    {
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        DateOfBirth = dateOfBirth;
        Gender = gender;
    }
    
    public void UpdateContactInfo(string? phone, string? email, string? address, string? emergencyContact, string? emergencyPhone)
    {
        Phone = phone?.Trim();
        Email = email?.Trim().ToLowerInvariant();
        Address = address?.Trim();
        EmergencyContact = emergencyContact?.Trim();
        EmergencyPhone = emergencyPhone?.Trim();
    }
    
    public void UpdateInsurance(string? insuranceNumber)
    {
        InsuranceNumber = insuranceNumber?.Trim();
    }
    
    public void UpdateNotes(string? notes)
    {
        Notes = notes?.Trim();
    }
    
    public void SoftDelete(string deletedBy)
    {
        IsDeleted = true;
        DeletedBy = deletedBy;
        DeletedAt = DateTime.UtcNow;
    }
}
