using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ResultNet;

namespace AuthCheck.Application.UseCases.Role.GetByTenant;

public class GetRolesByTenantIdUseCase(RoleManager<ApplicationRole> roleManager, ILanguageProvider languageProvider)
{
    public async Task<Result<IEnumerable<RoleDto>>> ExecuteAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var rolesDb = await roleManager.Roles
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == tenantId)
            .ToListAsync(cancellationToken);

        var roles = rolesDb
            .Select(r => new RoleDto(
                r.Id, 
                r.KeyName, 
                r.Translations.GetValueOrDefault(languageProvider.CurrentLanguage, r.KeyName)
            ));

        return Result.Success<IEnumerable<RoleDto>>(roles);
    }
}
