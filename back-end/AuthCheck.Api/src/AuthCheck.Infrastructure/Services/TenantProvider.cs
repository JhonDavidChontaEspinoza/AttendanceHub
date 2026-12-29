using AuthCheck.Application.Interfaces;

namespace AuthCheck.Infrastructure.Services;

public class TenantProvider : ITenantProvider
{
    public Guid? TenantId { get; private set; }

    public void SetTenantId(Guid tenantId)
    {
        TenantId = tenantId;
    }
}
