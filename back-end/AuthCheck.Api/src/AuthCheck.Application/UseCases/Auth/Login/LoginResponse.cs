using AuthCheck.Application.Dtos;

namespace AuthCheck.Application.UseCases.Auth.Login;

public record LoginResponse(string AccessToken, DateTime Expiration, int ExpirationInSeconds, IList<string> Roles, string Path, IList<PermissionDto> Permissions, string Email, string RefreshToken, DateTime RefreshTokenExpiration);
