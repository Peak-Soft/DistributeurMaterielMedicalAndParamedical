using DentalManager.Domain.Enums;

namespace DentalManager.Domain.Entities;

/// <summary>
/// User entity for authentication and authorization.
/// </summary>
public class User : BaseEntity, ISoftDeletable, ITenantEntity
{
    public string Username { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? PasswordHash { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    
    // Audit
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Tenant
    public Guid TenantId { get; set; }
    
    public string FullName => $"{FirstName} {LastName}";
}
