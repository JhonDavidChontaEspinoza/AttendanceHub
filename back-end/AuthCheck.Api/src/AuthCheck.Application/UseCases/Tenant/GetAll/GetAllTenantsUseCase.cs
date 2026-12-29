using AuthCheck.Application.Interfaces;
using ResultNet;

namespace AuthCheck.Application.UseCases.Tenant.GetAll;

public class GetAllTenantsUseCase(ITenantService tenantService)
{
    public async Task<Result<IEnumerable<TenantDto>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var tenants = await tenantService.GetAllTenantsAsync(cancellationToken);
        return Result.Success(tenants);
    }
}
