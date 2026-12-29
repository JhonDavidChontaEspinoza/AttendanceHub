using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using SystemAcApi.Common.Authentication;
using Xunit;

namespace SystemAc.UnitTests;

public class ClaimsPrincipalExtensionsTests
{
    [Fact]
    public void GetUserName_FromJwtRegisteredClaimNames_ReturnsUserName()
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, "123"),
            new(JwtRegisteredClaimNames.Name, "arturo.velez"),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("tenant_id", "10")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var userName = principal.GetUserName();

        Assert.Equal("arturo.velez", userName);
    }

    [Fact]
    public void GetUserName_FromClaimTypesName_ReturnsUserName()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, "carlos.perez")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var userName = principal.GetUserName();

        Assert.Equal("carlos.perez", userName);
    }

    [Fact]
    public void GetUserName_FromUniqueName_ReturnsUserName()
    {
        var claims = new List<Claim>
        {
            new("unique_name", "mariana.lopez")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var userName = principal.GetUserName();

        Assert.Equal("mariana.lopez", userName);
    }

    [Fact]
    public void GetUserName_WhenPrincipalIsNull_ReturnsNull()
    {
        ClaimsPrincipal? principal = null;

        var userName = principal.GetUserName();

        Assert.Null(userName);
    }

    [Fact]
    public void GetUserIdAndTenantId_FromClaims_ReturnsParsedValues()
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, "42"),
            new("tenant_id", "99")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        Assert.Equal(42L, principal.GetUserId());
        Assert.Equal(99L, principal.GetTenantId());
    }
}
