using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace SystemAcApi.Common.Authentication;

public static class ClaimsPrincipalExtensions
{
    public static string? GetUserName(this ClaimsPrincipal? principal)
    {
        if (principal is null)
        {
            return null;
        }

        var name = principal.FindFirst(JwtRegisteredClaimNames.Name)?.Value
                ?? principal.FindFirst("name")?.Value
                ?? principal.FindFirst(ClaimTypes.Name)?.Value
                ?? principal.Identity?.Name
                ?? principal.FindFirst("unique_name")?.Value
                ?? principal.FindFirst("preferred_username")?.Value
                ?? principal.FindFirst("username")?.Value;

        return !string.IsNullOrWhiteSpace(name) ? name.Trim() : null;
    }

    public static long? GetUserId(this ClaimsPrincipal? principal)
    {
        if (principal is null)
        {
            return null;
        }

        var sub = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
               ?? principal.FindFirst("sub")?.Value
               ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return long.TryParse(sub, out var id) ? id : null;
    }

    public static long? GetTenantId(this ClaimsPrincipal? principal)
    {
        if (principal is null)
        {
            return null;
        }

        var tenant = principal.FindFirst("tenant_id")?.Value;
        return long.TryParse(tenant, out var id) ? id : null;
    }
}
