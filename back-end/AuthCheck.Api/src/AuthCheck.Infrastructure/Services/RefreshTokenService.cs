using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using AuthCheck.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace AuthCheck.Infrastructure.Services;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly AppDbContext _context;
    private readonly int _refreshTokenDays;
    private readonly string _refreshTokenKey;

    public RefreshTokenService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _refreshTokenKey = configuration["Auth:RefreshTokenKey"] ?? string.Empty;
        _refreshTokenDays = int.TryParse(configuration["Auth:RefreshTokenDays"], out var d) ? d : 30;
    }

    public async Task<(string Token, DateTime Expires)> CreateRefreshTokenAsync(Guid userId, string? deviceId = null)
    {
        var token = GenerateSecureToken();
        var hash = ComputeHmacSha256Hash(token);
        var now = DateTime.UtcNow;
        var expires = now.AddDays(_refreshTokenDays);

        var entity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = hash,
            DeviceId = deviceId,
            CreatedAt = now,
            ExpiresAt = expires,
            Revoked = false
        };

        _context.RefreshTokens.Add(entity);
        await _context.SaveChangesAsync();

        return (token, expires);
    }

    public async Task<(bool Valid, bool Reused, Guid? UserId, string? NewToken, DateTime? NewExpires)> ValidateAndRotateAsync(string token, string? deviceId = null)
    {
        var hash = ComputeHmacSha256Hash(token);
        var rt = await _context.RefreshTokens
            .Where(r => r.TokenHash == hash)
            .FirstOrDefaultAsync();

        if (rt == null)
            return (false, false, null, null, null);

        if (rt.Revoked)
        {
            // Re-use detection: token already revoked -> revoke all tokens for user as mitigation
            await RevokeAllAsync(rt.UserId);
            return (false, true, rt.UserId, null, null);
        }

        if (rt.ExpiresAt < DateTime.UtcNow)
        {
            return (false, false, rt.UserId, null, null);
        }

        // Consume (revocar) el token actual y generar uno nuevo (rotación)
        rt.Revoked = true;
        rt.RevokedAt = DateTime.UtcNow;

        // Generar nuevo token y hash
        var (newToken, newExpires) = await CreateRefreshTokenAsync(rt.UserId, deviceId);
        // obtener hash del creado (ya guardado) para enlazar replacedBy
        var newHash = ComputeHmacSha256Hash(newToken);
        rt.ReplacedByHash = newHash;

        await _context.SaveChangesAsync();

        return (true, false, rt.UserId, newToken, newExpires);
    }

    public async Task RevokeRefreshTokenAsync(Guid userId, string token)
    {
        var hash = ComputeHmacSha256Hash(token);
        var rt = await _context.RefreshTokens
            .Where(r => r.UserId == userId && r.TokenHash == hash)
            .FirstOrDefaultAsync();

        if (rt == null) return;

        rt.Revoked = true;
        rt.RevokedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    public async Task RevokeAllAsync(Guid userId)
    {
        var tokens = await _context.RefreshTokens
            .Where(r => r.UserId == userId && !r.Revoked)
            .ToListAsync();

        foreach (var t in tokens)
        {
            t.Revoked = true;
            t.RevokedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    private static string GenerateSecureToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    private string ComputeHmacSha256Hash(string token)
    {
        var key = Encoding.UTF8.GetBytes(_refreshTokenKey);
        using var hmac = new HMACSHA256(key);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}
