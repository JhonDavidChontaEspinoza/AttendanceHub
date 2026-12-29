using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AuthCheck.Application.UseCases.Role.Delete;

public class DeleteRoleUseCase(RoleManager<ApplicationRole> roleManager)
{
    public async Task ExecuteAsync(string roleId, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null)
        {
            throw new KeyNotFoundException($"No se encontró el rol con ID '{roleId}'.");
        }

        var result = await roleManager.DeleteAsync(role);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Error al eliminar el rol: {errors}");
        }
    }
}