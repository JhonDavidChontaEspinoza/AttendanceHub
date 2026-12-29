using AuthCheck.Application.Interfaces;

namespace AuthCheck.Application.UseCases.Auth.GenerateTokens.Generic;

public class GenerateGenericTokenUseCase(IPurposeTokenService tokenService)
{

    public Task<GenerateGenericTokenResponse> ExecuteAsync(GenerateGenericTokenRequest input)
    {
        var lifespan = TimeSpan.FromMinutes(input.DurationDays);
        var token = tokenService.GenerateToken(input.Provider, lifespan, input.UserDataDto);

        var output = new GenerateGenericTokenResponse(
            input.Provider,
            lifespan.TotalHours,
            token
        );
        return Task.FromResult(output);
    }
}
