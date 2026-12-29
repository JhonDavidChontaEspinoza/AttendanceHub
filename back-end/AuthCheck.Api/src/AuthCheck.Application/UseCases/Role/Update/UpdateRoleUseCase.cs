using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AuthCheck.Application.UseCases.Role.Update;

public class UpdateRoleUseCase(RoleManager<ApplicationRole> roleManager)
{
    public async Task ExecuteAsync(string roleId, UpdateRoleRequest input, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null)
        {
            throw new KeyNotFoundException($"No se encontró el rol con ID '{roleId}'.");
        }

        // Actualizamos el nombre clave, traducciones y guardamos los cambios.
        role.KeyName = input.NewKeyName;
        role.Name = input.NewKeyName;
        role.NormalizedName = roleManager.NormalizeKey(input.NewKeyName); // No olvides normalizar el nombre
        role.Translations = input.Translations ?? [];

        var result = await roleManager.UpdateAsync(role);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Error al actualizar el rol: {errors}");
        }
    }
}