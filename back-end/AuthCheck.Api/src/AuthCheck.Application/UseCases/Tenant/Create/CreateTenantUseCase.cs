using AuthCheck.Application.Interfaces;

namespace AuthCheck.Application.UseCases.Tenant.Create;

public class CreateTenantUseCase(ITenantService tenantService)
{
    public async Task<CreateTenantResponse> ExecuteAsync(CreateTenantRequest input, CancellationToken cancellationToken)
    {
        var tenantId = await tenantService.CreateTenantWithDefaultSeedAsync(
            input.Name,
            input.Code,
            input.Domain,
            input.AdminEmail,
            input.AdminPassword,
            cancellationToken);

        return new CreateTenantResponse(tenantId, input.Name, input.AdminEmail);
    }
}
