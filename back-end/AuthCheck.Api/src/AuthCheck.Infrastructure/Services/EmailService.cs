using AuthCheck.Application.Dtos;
using AuthCheck.Application.Interfaces;
using AuthCheck.Infrastructure.Configuration;
using Mailjet.Client;
using Mailjet.Client.TransactionalEmails;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Web; // Para Debug.WriteLine

namespace AuthCheck.Infrastructure.Services;
// En producción, aquí iría la lógica para enviar un email real.
public class EmailService : IEmailService
{
    private readonly MailjetSettings _mailjetSettings;
    private readonly IEmailTemplateService _templateService;
    private readonly IOptions<FrontEndUrlsOptionsDto> _serviceUrlsOptions;

    public EmailService(IOptions<MailjetSettings> mailjetSettings, IEmailTemplateService templateService, IOptions<FrontEndUrlsOptionsDto> serviceUrlsOptions)
    {
        _mailjetSettings = mailjetSettings.Value;
        _templateService = templateService;
        _serviceUrlsOptions = serviceUrlsOptions;
    }

    public Task SendPasswordResetEmailAsync(string toEmail, string resetToken)
    {
        // En un proyecto real, aquí construirías una URL y el cuerpo del email.
        // Por ejemplo: var resetLink = $"https://miapp.com/reset-password?token={resetToken}&email={toEmail}";

        Debug.WriteLine("--- SIMULANDO ENVÍO DE EMAIL ---");
        Debug.WriteLine($"Para: {toEmail}");
        Debug.WriteLine("Asunto: Restablece tu contraseña");
        Debug.WriteLine("Cuerpo: Usa el siguiente token para restablecer tu contraseña.");
        Debug.WriteLine($"Token: {resetToken}");
        Debug.WriteLine("----------------------------------");

        // Simulamos una operación asíncrona.
        return Task.CompletedTask;
    }

    public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlMessage)
    {
        var client = new MailjetClient(_mailjetSettings.ApiKey, _mailjetSettings.ApiSecret);

        var email = new TransactionalEmailBuilder()
            .WithFrom(new SendContact(_mailjetSettings.FromEmail, _mailjetSettings.FromName))
            .WithSubject(subject)
            .WithHtmlPart(htmlMessage)
            .WithTo(new SendContact(toEmail))
            .Build();

        var response = await client.SendTransactionalEmailAsync(email);

        // Puedes agregar un log aquí con la respuesta

        // Mailjet devuelve 200 OK si la API aceptó el mensaje
        return response.Messages.Length > 0 &&
               response.Messages[0].Status == "success";
    }

    public async Task SendEmailChangeConfirmationEmailAsync(string toEmail, string newEmail, string userId, string token)
    {
        // Construir el enlace de confirmación
        var encodedToken = HttpUtility.UrlEncode(token);
        var encodedEmail = HttpUtility.UrlEncode(newEmail);
        var confirmLink = $"{_serviceUrlsOptions.Value.WebClient}/zennith/view/change-email?userId={userId}&newEmail={encodedEmail}&token={encodedToken}";

        // --- Preparar Plantilla ---
        var replacements = new Dictionary<string, string>
            {
                { "UserName", "PEPe" },
                { "ActivationLink", confirmLink }
            };

        var template = await _templateService.GetTemplateAsync("change_email_confirmation.html", replacements);

        //var activationLink = $"{serviceUrlsOptions.Value.WebClient}/zennith/view/reset-password?token={encodedToken}&email={encodedEmailOrUsername}";
        //var body = template.Replace("{{ConfirmationLink}}", confirmLink);

        await SendEmailAsync(newEmail, "Confirma tu cambio de correo electrónico", template);
    }
}