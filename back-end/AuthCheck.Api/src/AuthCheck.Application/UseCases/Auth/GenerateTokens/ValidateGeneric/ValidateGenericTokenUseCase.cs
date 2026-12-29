using AuthCheck.Application.Interfaces;
using ResultNet;

namespace AuthCheck.Application.UseCases.Auth.GenerateTokens.ValidateGeneric;

public class ValidateGenericTokenUseCase(IPurposeTokenService tokenService)
{
    public async Task<Result<ValidateGenericTokenResponse>> ExecuteAsync(ValidateGenericTokenRequest input)
    {
        var (isValid, principal, error) = await tokenService.ValidateToken(input.Token);

        if (!isValid || principal == null)
        {
            return Result.Failure<ValidateGenericTokenResponse>().WithMessage("Validation failed.");
        }

        var provider = principal.Claims.FirstOrDefault(c => c.Type == "provider")?.Value ?? "unknown";
        var expClaim = principal.Claims.FirstOrDefault(c => c.Type == "exp")?.Value;
        var expiresAt = (expClaim != null)
            ? DateTimeOffset.FromUnixTimeSeconds(long.Parse(expClaim)).UtcDateTime
            : (DateTime?)null;

        return Result.Success(new ValidateGenericTokenResponse(true, provider, expiresAt, ""));
    }
}
