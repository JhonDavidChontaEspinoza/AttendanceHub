using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AuthCheck.Application.UseCases.Auth.UserLogin.GetAllForUser;

public class GetUserLoginsUseCase(UserManager<ApplicationUser> userManager)
{
    // Busca si el usuario tiene logins externos asociados
    // Ejemplos: Google, Facebook, etc.
    public async Task<IEnumerable<UserLoginDto>> ExecuteAsync(ClaimsPrincipal userPrincipal)
    {
        var user = await userManager.GetUserAsync(userPrincipal);
        if (user is null)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var logins = await userManager.GetLoginsAsync(user);

        return logins.Select(login => new UserLoginDto(login.LoginProvider, login.ProviderDisplayName!));
    }
}
