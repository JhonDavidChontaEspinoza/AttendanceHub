using AuthCheck.Application.Interfaces;
using ResultNet;

namespace AuthCheck.Application.UseCases.Me.GetRoles;

public class GetMyRolesUseCase(IIdentityService identityService)
{
    public async Task<Result<IEnumerable<string>>> ExecuteAsync(string userId)
    {
        if (!Guid.TryParse(userId, out var guidUserId))
        {
            return Result.Failure<IEnumerable<string>>().WithMessage("ID de usuario inválido.");
        }

        var roles = await identityService.GetRolesAsync(guidUserId);
        return Result.Success<IEnumerable<string>>(roles);
    }
}
