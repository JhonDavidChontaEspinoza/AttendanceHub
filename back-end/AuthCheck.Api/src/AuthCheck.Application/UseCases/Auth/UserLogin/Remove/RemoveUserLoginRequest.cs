namespace AuthCheck.Application.UseCases.Auth.UserLogin.Remove;

public record RemoveUserLoginRequest(string LoginProvider, string ProviderKey);
