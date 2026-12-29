using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AuthCheck.Application.UseCases.User.Delete;

public class DeleteUserUseCase(UserManager<ApplicationUser> userManager)
{
    public async Task ExecuteAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            throw new KeyNotFoundException($"No se encontró el usuario con ID '{userId}'.");
        }

        var result = await userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Error al eliminar el usuario: {errors}");
        }
    }
}
