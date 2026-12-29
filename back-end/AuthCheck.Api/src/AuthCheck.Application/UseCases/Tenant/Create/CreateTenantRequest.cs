namespace AuthCheck.Application.UseCases.Tenant.Create;

public record CreateTenantRequest(
    string Name,
    string Code,
    string Domain,
    string AdminEmail,
    string AdminPassword
);
