using AuthCheck.Application.Interfaces;
using AuthCheck.Application.UseCases.Auth.Login;

namespace AuthCheck.Application.UseCases.Auth.QrConsume;

public class ConsumeQrLoginSessionUseCase(
    IQrLoginSessionService qrLoginSessionService,
    IIdentityService identityService,
    ITokenGeneratorService tokenGenerator,
    IRefreshTokenService refreshTokenService,
    ITenantProvider tenantProvider)
{
    public async Task<LoginResponse?> ExecuteAsync(string token, string? ip, string? userAgent)
    {
        var (consumed, userIdString, expired, alreadyUsed) = await qrLoginSessionService.ConsumeAsync(token, ip, userAgent);

        if (!consumed || string.IsNullOrWhiteSpace(userIdString))
            return null;

        if (!Guid.TryParse(userIdString, out var userId))
            return null;

        var userTenantId = await identityService.GetUserTenantIdAsync(userId);
        if (userTenantId == null)
            return null;

        tenantProvider.SetTenantId(userTenantId.Value);

        var roles = await identityService.GetRolesAsync(userId);
        var permissions = await identityService.GetPermissionsByRolesAsync(roles);
        var userInfo = await identityService.GetUserBasicInfoAsync(userId);

        var userName = userInfo?.UserName ?? string.Empty;
        var email = userInfo?.Email ?? string.Empty;

        var (accessToken, expiration, expirationInSeconds) = tokenGenerator.GenerateToken(userId, userName, roles, userTenantId.Value);
        var (refreshToken, refreshTokenExpiration) = await refreshTokenService.CreateRefreshTokenAsync(userId, userAgent);

        var path = roles.Contains("ADMIN") ? "/admin-dashboard" : "/employee-dashboard";

        return new LoginResponse(accessToken, expiration, expirationInSeconds, roles, path, permissions, email, refreshToken, refreshTokenExpiration);
    }
}

