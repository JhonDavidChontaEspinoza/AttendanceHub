using System.Text;

namespace SystemAcApi.Common.Authentication;

public sealed class ExternalJwtOptions
{
    public const string SectionName = "Auth:Jwt";

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string SigningKey { get; init; } = string.Empty;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Issuer))
        {
            throw new InvalidOperationException($"Configuration '{SectionName}:Issuer' is required.");
        }

        if (string.IsNullOrWhiteSpace(Audience))
        {
            throw new InvalidOperationException($"Configuration '{SectionName}:Audience' is required.");
        }

        if (string.IsNullOrWhiteSpace(SigningKey) || Encoding.UTF8.GetByteCount(SigningKey) < 32)
        {
            throw new InvalidOperationException(
                $"Configuration '{SectionName}:SigningKey' must contain at least 32 UTF-8 bytes for HS256.");
        }
    }
}
