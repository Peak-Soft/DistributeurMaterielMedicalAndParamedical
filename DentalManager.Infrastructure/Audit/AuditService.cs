using DentalManager.Application.Common.Interfaces;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DentalManager.Infrastructure.Audit;

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AuditService> _logger;

    public AuditService(ApplicationDbContext context, ILogger<AuditService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<AuditEntry>> GetEntityAuditHistoryAsync(
        Guid entityId,
        string entityType,
        CancellationToken ct = default)
    {
        // In a real implementation, you'd have a separate AuditLog table in the DB.
        // For now we return an empty list — the infrastructure audit is handled
        // by BaseEntity.CreatedAt/ModifiedAt/DeletedAt. The full audit trail would
        // require persisting AuditEntry rows to a dedicated table.
        _logger.LogDebug("Audit history requested for {EntityType}/{EntityId}", entityType, entityId);
        return await Task.FromResult(Enumerable.Empty<AuditEntry>());
    }

    public async Task<IEnumerable<AuditEntry>> GetUserAuditTrailAsync(
        string userId,
        DateTime? from,
        DateTime? to,
        CancellationToken ct = default)
    {
        _logger.LogDebug("Audit trail requested for user {UserId} from {From} to {To}", userId, from, to);
        return await Task.FromResult(Enumerable.Empty<AuditEntry>());
    }

    public Task<int> SaveAuditEntryAsync(AuditEntry entry, CancellationToken ct = default)
    {
        // Persist to a dedicated AuditLogs table in the real implementation.
        // For now, log it and return success.
        _logger.LogInformation(
            "Audit: {Action} on {EntityType}/{EntityId} by {UserId} at {Timestamp}",
            entry.Action, entry.EntityType, entry.EntityId, entry.UserId, entry.Timestamp);
        return Task.FromResult(1);
    }

    /// <summary>
    /// Creates an AuditEntry from a DbContext entry for explicit audit logging.
    /// </summary>
    public static AuditEntry FromEntityState(
        string userId,
        string userName,
        string entityType,
        Guid entityId,
        EntityState state,
        Dictionary<string, (object? Old, object? New)>? changes = null)
    {
        var action = state switch
        {
            EntityState.Added => "Created",
            EntityState.Modified => "Updated",
            EntityState.Deleted => "Deleted",
            _ => "Unknown"
        };

        return new AuditEntry
        {
            UserId = userId,
            UserName = userName,
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            OldValues = changes != null ? JsonSerializer.Serialize(changes.ToDictionary(k => k.Key, v => v.Value.Old)) : null,
            NewValues = changes != null ? JsonSerializer.Serialize(changes.ToDictionary(k => k.Key, v => v.Value.New)) : null,
            Changes = changes != null ? JsonSerializer.Serialize(changes.Keys.ToList()) : null
        };
    }
}
