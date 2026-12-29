namespace AuthCheck.Application.Interfaces;

public interface IQrLoginSessionService
{
    Task<(string Token, DateTime ExpiresAt)> CreateAsync(string userId, TimeSpan ttl);
    Task<(bool Consumed, string? UserId, bool Expired, bool AlreadyUsed)> ConsumeAsync(string token, string? ip, string? userAgent);
    Task<(bool Exists, bool Consumed, bool Expired)> GetStatusAsync(string token, string userId);
}
