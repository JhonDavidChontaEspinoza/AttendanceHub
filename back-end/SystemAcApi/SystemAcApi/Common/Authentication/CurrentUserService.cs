using Microsoft.AspNetCore.Http;

namespace SystemAcApi.Common.Authentication;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public string? UserName => httpContextAccessor.HttpContext?.User.GetUserName();
    public long? UserId => httpContextAccessor.HttpContext?.User.GetUserId();
    public long? TenantId => httpContextAccessor.HttpContext?.User.GetTenantId();
}
