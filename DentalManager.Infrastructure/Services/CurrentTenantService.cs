using DentalManager.Application.Common.Interfaces;

namespace DentalManager.Infrastructure.Services;

public class CurrentTenantService : ICurrentTenantService
{
    private Guid _tenantId = Guid.Empty;

    public Guid TenantId => _tenantId;

    public void SetTenantId(Guid tenantId)
    {
        _tenantId = tenantId;
    }
}