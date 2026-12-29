using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AuthCheck.Application.UseCases.Role.Create;

public class CreateRoleUseCase(RoleManager<ApplicationRole> roleManager, ITenantProvider tenantProvider, ILanguageProvider languageProvider)
{
    public async Task<RoleDto> ExecuteAsync(CreateRoleRequest input, CancellationToken cancellationToken)
    {
        // Verificamos si el rol ya existe para evitar duplicados.
        var roleExists = await roleManager.RoleExistsAsync(input.KeyName);
        if (roleExists)
        {
            throw new InvalidOperationException($"El rol '{input.KeyName}' ya existe.");
        }

        var tenantId = tenantProvider.TenantId ?? throw new InvalidOperationException("No se ha resuelto el Tenant para esta solicitud.");

        var newRole = new ApplicationRole(input.KeyName)
        {
            TenantId = tenantId,
            Translations = input.Translations ?? []
        };
        var result = await roleManager.CreateAsync(newRole);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Error al crear el rol: {errors}");
        }

        return new RoleDto(
            newRole.Id, 
            newRole.KeyName, 
            newRole.Translations.GetValueOrDefault(languageProvider.CurrentLanguage, newRole.KeyName)
        );
    }
}