namespace SystemAcApi.Common.Authentication;

public interface ICurrentUserService
{
    string? UserName { get; }
    long? UserId { get; }
    long? TenantId { get; }
}
