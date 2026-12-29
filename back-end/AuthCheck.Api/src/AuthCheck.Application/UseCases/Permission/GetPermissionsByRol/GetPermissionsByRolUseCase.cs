using AuthCheck.Application.Interfaces;
using ResultNet;

namespace AuthCheck.Application.UseCases.Permission.GetPermissionsByRol;

public class GetPermissionsByRolUseCase(IIdentityService identityService)
{
    private readonly IIdentityService _identityService = identityService;

    public async Task<Result<GetPermissionsByRolResponse?>> ExecuteAsync(GetPermissionsByRolRequest input)
    {
        var permissions = await _identityService.GetPermissionsByRolIdsAsync(input.rolIds);
        return new GetPermissionsByRolResponse(permissions);
    }
}