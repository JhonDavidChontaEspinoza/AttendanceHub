using AuthCheck.Application.Interfaces;
using ResultNet;

namespace AuthCheck.Application.UseCases.Auth.ChangeEmail.ConfirmChange;

public class ConfirmChangeEmailUseCase(IIdentityService identityService)
{
    public async Task<Result<bool>> ExecuteAsync(ConfirmChangeEmailRequest input)
    {
        var response = await identityService.ConfirmChangeEmailAsync(input.UserId, input.NewEmail, input.Token);
        return Result.Success(response);
    }
}
