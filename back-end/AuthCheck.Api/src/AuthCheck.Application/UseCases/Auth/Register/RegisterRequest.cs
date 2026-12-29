namespace AuthCheck.Application.UseCases.Auth.Register;

public record RegisterRequest(string UserName, string Email, string Password, string Token);

