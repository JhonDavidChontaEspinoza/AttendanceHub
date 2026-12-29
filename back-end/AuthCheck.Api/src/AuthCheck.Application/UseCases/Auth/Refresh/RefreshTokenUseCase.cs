using AuthCheck.Application.Interfaces;
using AuthCheck.Application.UseCases.Auth.Login;
using ResultNet;

namespace AuthCheck.Application.UseCases.Auth.Refresh;

public class RefreshTokenUseCase(
    IRefreshTokenService refreshTokenService,
    ITokenGeneratorService tokenGeneratorService,
    IIdentityService identityService,
    ITenantProvider tenantProvider)
{
    public async Task<Result<LoginResponse?>> ExecuteAsync(string refreshToken)
    {
        var (valid, reused, userId, newRefresh, newRefreshExpires) = await refreshTokenService.ValidateAndRotateAsync(refreshToken);
        if (reused)
        {
            return Result.Failure<LoginResponse?>().WithMessage("Refresh token reuse detected. All tokens revoked. Please login again.");
        }

        if (!valid || userId == null)
        {
            return Result.Failure<LoginResponse?>().WithMessage("Invalid refresh token.");
        }

        // Get user tenant
        var userTenantId = await identityService.GetUserTenantIdAsync(userId.Value);
        if (userTenantId == null)
        {
            return Result.Failure<LoginResponse?>().WithMessage("User tenant context not found.");
        }

        tenantProvider.SetTenantId(userTenantId.Value);

        // Load user roles and permissions
        var roles = await identityService.GetRolesAsync(userId.Value);
        var permissions = await identityService.GetPermissionsByRolesAsync(roles);

        // Get basic user info
        var userInfo = await identityService.GetUserBasicInfoAsync(userId.Value);
        var userName = userInfo?.UserName ?? string.Empty;
        var email = userInfo?.Email ?? string.Empty;

        // Generate new access token
        var (token, expiration, expirationInSeconds) = tokenGeneratorService.GenerateToken(userId.Value, userName, roles, userTenantId.Value);

        var path = roles.Contains("ADMIN") ? "/admin-dashboard" : "/employee-dashboard";

        var output = new LoginResponse(token, expiration, expirationInSeconds, roles, path, permissions, email, newRefresh!, newRefreshExpires!.Value);
        return output;
    }
}

