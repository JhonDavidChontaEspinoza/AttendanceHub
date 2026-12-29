using AuthCheck.Application.Dtos;
using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ResultNet;
using System.Web;

namespace AuthCheck.Application.UseCases.Auth.PasswordReset.ForgotPassword;

public class ForgotPasswordUseCase(
    UserManager<ApplicationUser> userManager,
    IEmailService emailService,
    IEmailTemplateService templateService,
    IOptions<FrontEndUrlsOptionsDto> serviceUrlsOptions)
{
    public async Task<Result> ExecuteAsync(ForgotPasswordRequest input, CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(userManager, input.EmailOrUsername);
        if (user is null)
        {
            return Result.Failure().WithMessage("Usuario no encontrado.");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        var encodedToken = HttpUtility.UrlEncode(token);
        var userEmail = user.Email ?? throw new InvalidOperationException("El usuario no tiene un correo electrónico registrado.");
        var encodedEmailOrUsername = HttpUtility.UrlEncode(userEmail);
        var activationLink = $"{serviceUrlsOptions.Value.WebClient}/zennith/view/reset-password?token={encodedToken}&email={encodedEmailOrUsername}";

        // --- Preparar Plantilla ---
        var replacements = new Dictionary<string, string>
            {
                { "UserName", user.UserName! },
                { "ActivationLink", activationLink }
            };

        string htmlBody;
        try
        {
            htmlBody = await templateService.GetTemplateAsync("recover_password.html", replacements);
        }
        catch (Exception)
        {
            return Result.Failure().WithMessage("Error al cargar la plantilla de correo.");
        }

        // --- Enviar Correo ---
        var success = await emailService.SendEmailAsync(
            userEmail,
            "Recuperar contraseña de Zenith ERP",
            htmlBody);

        return Result.Success(success);
    }

    private static async Task<ApplicationUser?> FindUserAsync(
        UserManager<ApplicationUser> userManager,
        string emailOrUsername)
    {
        ApplicationUser? user = null;

        // 1. Buscar usuario por Email o Username
        // Primero intentar como email
        if (emailOrUsername.Contains("@"))
        {
            user = await userManager.FindByEmailAsync(emailOrUsername);
        }

        // Si no se encontró, intentar como username
        if (user is null)
            user = await userManager.FindByNameAsync(emailOrUsername);

        // 2. Si no existe el usuario, retornar null (seguridad)
        if (user is null)
            return null;

        return user;
    }

}
