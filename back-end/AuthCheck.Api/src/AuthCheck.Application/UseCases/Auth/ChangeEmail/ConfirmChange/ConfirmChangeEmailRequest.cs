namespace AuthCheck.Application.UseCases.Auth.ChangeEmail.ConfirmChange;

public class ConfirmChangeEmailRequest
{
    public string UserId { get; set; } = string.Empty;
    public string NewEmail { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
