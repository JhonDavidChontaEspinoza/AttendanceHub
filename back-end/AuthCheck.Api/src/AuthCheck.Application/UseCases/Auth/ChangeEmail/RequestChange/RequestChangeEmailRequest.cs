namespace AuthCheck.Application.UseCases.Auth.ChangeEmail.RequestChange;

public class RequestChangeEmailRequest
{
    public string CurrentEmail { get; set; } = string.Empty;
    public string NewEmail { get; set; } = string.Empty;
    public string CurrentPassword { get; set; } = string.Empty;
}

