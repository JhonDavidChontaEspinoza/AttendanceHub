using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using ResultNet;

namespace AuthCheck.Application.UseCases.Auth.PasswordReset.Reset;

public class ResetPasswordUseCase(UserManager<ApplicationUser> userManager)
{
    public async Task<Result<IdentityResult>> ExecuteAsync(ResetPasswordRequest input, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(input.Email);
        if (user is null)
            return Result.Failure<IdentityResult>().WithMessage("Error al restablecer la contraseña.");

        // Esta línea BUSCA Y VALIDA el token en la tabla AspNetUserTokens.
        // Si es válido, actualiza la contraseña y el token se invalida.
        var result = await userManager.ResetPasswordAsync(user, input.Token, input.NewPassword);
        if (!result.Succeeded)
        {
            return Result.Failure<IdentityResult>()
                .WithMessage(result.Errors.FirstOrDefault()!.Description)
                .WithCode(result.Errors.FirstOrDefault()!.Code);
        }

        return Result.Success(result);
    }
}
