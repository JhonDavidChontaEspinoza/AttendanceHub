using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using AuthCheck.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace AuthCheck.Infrastructure.Services;

public class QrLoginSessionService(AppDbContext context) : IQrLoginSessionService
{
    public async Task<(string Token, DateTime ExpiresAt)> CreateAsync(string userId, TimeSpan ttl)
    {
        var token = GenerateSecureToken();
        var now = DateTime.UtcNow;
        var expiresAt = now.Add(ttl);

        var session = new QrLoginSession
        {
            Id = Guid.NewGuid(),
            Token = token,
            UserId = userId,
            CreatedAt = now,
            ExpiresAt = expiresAt,
            IsConsumed = false,
            UsedAt = null
        };

        context.Set<QrLoginSession>().Add(session);
        await context.SaveChangesAsync();

        return (token, expiresAt);
    }

    public async Task<(bool Consumed, string? UserId, bool Expired, bool AlreadyUsed)> ConsumeAsync(string token, string? ip, string? userAgent)
    {
        var now = DateTime.UtcNow;

        var session = await context.Set<QrLoginSession>()
            .FirstOrDefaultAsync(x => x.Token == token);

        if (session is null)
            return (false, null, false, false);

        if (session.IsConsumed || session.UsedAt.HasValue)
            return (false, session.UserId, false, true);

        if (session.ExpiresAt <= now)
            return (false, session.UserId, true, false);

        session.IsConsumed = true;
        session.UsedAt = now;
        session.ConsumedByIp = ip;
        session.ConsumedUserAgent = userAgent;

        await context.SaveChangesAsync();

        return (true, session.UserId, false, false);
    }

    public async Task<(bool Exists, bool Consumed, bool Expired)> GetStatusAsync(string token, string userId)
    {
        var now = DateTime.UtcNow;

        var session = await context.Set<QrLoginSession>()
            .FirstOrDefaultAsync(x => x.Token == token && x.UserId == userId);

        if (session is null)
            return (false, false, false);

        var expired = session.ExpiresAt <= now;
        var consumed = session.IsConsumed || session.UsedAt.HasValue;

        return (true, consumed, expired);
    }

    private static string GenerateSecureToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}
