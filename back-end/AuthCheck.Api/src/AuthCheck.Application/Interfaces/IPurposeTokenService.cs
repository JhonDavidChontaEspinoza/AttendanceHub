using AuthCheck.Application.Dtos;
using System.Security.Claims;

namespace AuthCheck.Application.Interfaces;

public interface IPurposeTokenService
{
    string GenerateToken(string provider, TimeSpan lifespan, UserDataDto? userDataDto);
    Task<(bool IsValid, ClaimsPrincipal? Principal, string? Error)> ValidateToken(string token);
    Task RevokeTokenAsync(string token);
    Task<UserDataDto?> GetUserDataFromTokenAsync(string token);
}