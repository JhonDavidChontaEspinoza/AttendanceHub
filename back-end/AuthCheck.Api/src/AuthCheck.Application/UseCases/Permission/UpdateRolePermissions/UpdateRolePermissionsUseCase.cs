using AuthCheck.Application.Interfaces;
using ResultNet;

namespace AuthCheck.Application.UseCases.Permission.UpdateRolePermissions;

public class UpdateRolePermissionsUseCase(IIdentityService identityService)
{
    public async Task<Result<bool?>> ExecuteAsync(UpdateRolePermissionsRequest input)
    {
        await identityService.UpdateRolePermissionsAsync(input);
        return Result.Success<bool?>(true);
    }
}