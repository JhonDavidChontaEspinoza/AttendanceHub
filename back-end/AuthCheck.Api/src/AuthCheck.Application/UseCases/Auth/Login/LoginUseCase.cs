using AuthCheck.Application.Interfaces;

namespace AuthCheck.Application.UseCases.Auth.Login;

public class LoginUseCase(
    IIdentityService identityService,
    ITokenGeneratorService tokenGenerator,
    IRefreshTokenService refreshTokenService,
    ITenantProvider tenantProvider)
{
    public async Task<LoginResponse?> ExecuteAsync(LoginRequest input)
    {
        // 1. Validar la existencia del usuario y su contraseña
        var userResult = await identityService.FindUserAsync(input.UserName, input.Password);

        if (userResult == null || !userResult.Value.Succeeded)
        {
            return null;
        }

        var (succeeded, userId, userName, email) = userResult.Value;

        // 2. OBTENER LOS ROLES DEL USUARIO
        var roles = await identityService.GetRolesAsync(userId);

        // 3. OBTENER LOS PERMISOS BASADOS EN LOS ROLES
        var permissions = await identityService.GetPermissionsByRolesAsync(roles);

        // 4. GENERAR EL TOKEN JWT PASANDO LOS ROLES        
        var tenantId = tenantProvider.TenantId ?? throw new InvalidOperationException("Contexto de tenant requerido.");
        var (token, expiration, expirationInSeconds) = tokenGenerator.GenerateToken(userId, userName, roles, tenantId);

        // 5. Generar refresh token y persistir
        var (refreshToken, refreshExpires) = await refreshTokenService.CreateRefreshTokenAsync(userId);

        var path = string.Empty;
        if (roles.Contains("ADMIN"))
            path = "/admin-dashboard";
        else
            path = "/employee-dashboard";

        return new LoginResponse(token, expiration, expirationInSeconds, roles, path, permissions, email, refreshToken, refreshExpires);
    }
}
