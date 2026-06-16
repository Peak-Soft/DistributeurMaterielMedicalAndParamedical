using DentalManager.Application.Common.Interfaces;

namespace DentalManager.Infrastructure.Audit;

public interface IAuditService
{
    Task<IEnumerable<AuditEntry>> GetEntityAuditHistoryAsync(Guid entityId, string entityType, CancellationToken ct = default);
    Task<IEnumerable<AuditEntry>> GetUserAuditTrailAsync(string userId, DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<int> SaveAuditEntryAsync(AuditEntry entry, CancellationToken ct = default);
}

public class AuditEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string UserId { get; set; } = null!;
    public string? UserName { get; set; }
    public string EntityType { get; set; } = null!;
    public Guid EntityId { get; set; }
    public string Action { get; set; } = null!; // Created, Updated, Deleted
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? Changes { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}
