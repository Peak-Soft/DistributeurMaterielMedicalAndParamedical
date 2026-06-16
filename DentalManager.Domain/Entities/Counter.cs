namespace DentalManager.Domain.Entities;

public class Counter : BaseEntity, ITenantEntity
{
    public string Type { get; set; } = null!;
    public string Prefix { get; set; } = null!;
    public int CurrentValue { get; set; }
    public int Padding { get; set; } = 5;
    public bool ResetAnnually { get; set; }
    public int Year { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public Guid TenantId { get; set; }
}
