namespace AuthCheck.Application.UseCases.Auth.QrCreate;

public record QrCreateResponse(string Url, string Token, DateTime ExpiresAt);

