using AuthCheck.Application.Dtos;
using AuthCheck.Application.Interfaces;
using ResultNet;

namespace AuthCheck.Application.UseCases.Me.GetPermissions;

public class GetMyPermissionsUseCase(IIdentityService identityService)
{
    public async Task<Result<IEnumerable<PermissionDto>>> ExecuteAsync(string userId)
    {
        if (!Guid.TryParse(userId, out var guidUserId))
        {
            return Result.Failure<IEnumerable<PermissionDto>>().WithMessage("ID de usuario inválido.");
        }

        var roles = await identityService.GetRolesAsync(guidUserId);
        var permissions = await identityService.GetPermissionsByRolesAsync(roles);
        return Result.Success<IEnumerable<PermissionDto>>(permissions);
    }
}
