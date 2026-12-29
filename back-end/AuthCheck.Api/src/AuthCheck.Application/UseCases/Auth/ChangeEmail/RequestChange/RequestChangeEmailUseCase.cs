using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using ResultNet;

namespace AuthCheck.Application.UseCases.Auth.ChangeEmail.RequestChange;

public class RequestChangeEmailUseCase(
    IIdentityService identityService,
    IEmailService emailService,
    UserManager<ApplicationUser> userManager)
{
    public async Task<Result> ExecuteAsync(RequestChangeEmailRequest input)
    {
        var user = await userManager.FindByEmailAsync(input.CurrentEmail);
        if (user == null)
        {
            // No revelar si el usuario existe o no
            return Result.Success(false).WithCode("user_not_found");
        }

        var passwordCorrect = await identityService.CheckUserPasswordAsync(user.Id, input.CurrentPassword);
        if (!passwordCorrect)
        {
            // Contraseña incorrecta
            return Result.Success(false).WithCode("invalid_password");
        }

        // Validar que el nuevo email no esté ya en uso por OTRO usuario        
        var otherUser = await userManager.FindByEmailAsync(input.NewEmail);

        if (otherUser != null && otherUser.Id == user.Id)
        {
            // El nuevo email es igual al actual
            return Result.Success(false).WithCode("email_same_as_current");
        }

        if (otherUser != null && otherUser.Id != user.Id)
        {
            // El nuevo email ya está tomado
            return Result.Success(false).WithCode("email_already_exists");
        }

        var token = await identityService.GenerateChangeEmailTokenAsync(user.Id, input.NewEmail);


        await emailService.SendEmailChangeConfirmationEmailAsync(
            input.NewEmail, // Enviar al *nuevo* correo
            input.NewEmail,
            user.Id,
            token);

        return Result.Success(true);
    }
}
