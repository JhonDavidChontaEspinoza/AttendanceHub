using SystemAcApi.Common.Authentication;

namespace SystemAc.UnitTests;

public sealed class ExternalJwtOptionsTests
{
    [Fact]
    public void Validate_accepts_a_shared_hs256_key_and_token_issuer()
    {
        var options = new ExternalJwtOptions
        {
            Issuer = "https://localhost:7001",
            Audience = "https://localhost:7001",
            SigningKey = new string('k', 32),
        };

        options.Validate();
    }

    [Fact]
    public void Validate_rejects_a_missing_or_short_signing_key()
    {
        var options = new ExternalJwtOptions
        {
            Issuer = "https://localhost:7001",
            Audience = "https://localhost:7001",
            SigningKey = new string('k', 31),
        };

        var error = Assert.Throws<InvalidOperationException>(options.Validate);

        Assert.Contains("SigningKey", error.Message);
    }
}
