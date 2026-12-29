namespace AuthCheck.Application.Interfaces;

public interface IRefreshTokenService
{
    Task<(string Token, DateTime Expires)> CreateRefreshTokenAsync(Guid userId, string? deviceId = null);

    /// <summary>
    /// Valida y rota el refresh token. Si detecta reuse (token previamente revocado) devuelve Reused = true.
    /// Si la validación es exitosa devuelve Valid = true y NewToken con el nuevo refresh token en claro.
    /// </summary>
    Task<(bool Valid, bool Reused, Guid? UserId, string? NewToken, DateTime? NewExpires)> ValidateAndRotateAsync(string token, string? deviceId = null);
    Task RevokeRefreshTokenAsync(Guid userId, string token);
    Task RevokeAllAsync(Guid userId);
}
