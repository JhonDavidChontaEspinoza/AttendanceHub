using AuthCheck.Application.Dtos;

namespace AuthCheck.Application.UseCases.Auth.GenerateTokens.Generic;

public record GenerateGenericTokenRequest(string Provider, int DurationDays, UserDataDto? UserDataDto);
