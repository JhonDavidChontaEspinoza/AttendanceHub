namespace AuthCheck.Application.UseCases.Auth.GenerateTokens.Generic;

public record GenerateGenericTokenResponse(string Provider, double ExpirationHours, string Token);
