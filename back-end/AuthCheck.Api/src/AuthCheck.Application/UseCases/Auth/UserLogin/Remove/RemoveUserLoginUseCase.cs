using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AuthCheck.Application.UseCases.Auth.UserLogin.Remove;

public class RemoveUserLoginUseCase(UserManager<ApplicationUser> userManager)
{
    public async Task ExecuteAsync(ClaimsPrincipal userPrincipal, RemoveUserLoginRequest input)
    {
        var user = await userManager.GetUserAsync(userPrincipal);
        if (user is null)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var result = await userManager.RemoveLoginAsync(user, input.LoginProvider, input.ProviderKey);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Error al eliminar el inicio de sesión vinculado: {errors}");
        }
    }
}
