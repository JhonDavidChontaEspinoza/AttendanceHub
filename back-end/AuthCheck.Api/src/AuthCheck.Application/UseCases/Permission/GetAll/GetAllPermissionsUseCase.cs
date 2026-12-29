using AuthCheck.Application.Interfaces;
using ResultNet;

namespace AuthCheck.Application.UseCases.Permission.GetAll;

public class GetAllPermissionsUseCase(IIdentityService identityService)
{
    private readonly IIdentityService _identityService = identityService;
    public async Task<Result<GetAllPermissionsResponse?>> ExecuteAsync()
    {
        var permissions = await _identityService.GetAllPermissionsAsync();
        return new GetAllPermissionsResponse(permissions);
    }
}