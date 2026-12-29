namespace AuthCheck.Application.UseCases.Auth.GenerateTokens.ValidateGeneric;

public record ValidateGenericTokenResponse(bool IsValid, string Provider, DateTime? ExpiresAt, string Error);

