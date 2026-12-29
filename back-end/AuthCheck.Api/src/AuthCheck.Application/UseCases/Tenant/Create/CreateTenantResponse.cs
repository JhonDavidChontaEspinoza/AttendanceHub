namespace AuthCheck.Application.UseCases.Tenant.Create;

public record CreateTenantResponse(
    Guid TenantId,
    string TenantName,
    string AdminEmail
);
