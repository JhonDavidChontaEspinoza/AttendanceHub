namespace AuthCheck.Application.Interfaces;

public interface IEmailService
{
    Task SendPasswordResetEmailAsync(string toEmail, string resetToken);
    Task<bool> SendEmailAsync(string toEmail, string subject, string htmlMessage);
    Task SendEmailChangeConfirmationEmailAsync(string toEmail, string newEmail, string userId, string token);
}