using AuthCheck.Application.UseCases.Tenant;

namespace AuthCheck.Application.Interfaces;

public interface ITenantService
{
    Task<Guid> CreateTenantWithDefaultSeedAsync(
        string name,
        string code,
        string domain,
        string adminEmail,
        string adminPassword,
        CancellationToken cancellationToken);

    Task<IEnumerable<TenantDto>> GetAllTenantsAsync(CancellationToken cancellationToken);
    Task<TenantDto?> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<int> GetUserCountByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
