namespace AuthCheck.Application.UseCases.Tenant;

public record TenantDto(
    Guid Id,
    string Name,
    string Code,
    string Domain,
    int MaxUsers,
    DateTime CreatedAt
);
