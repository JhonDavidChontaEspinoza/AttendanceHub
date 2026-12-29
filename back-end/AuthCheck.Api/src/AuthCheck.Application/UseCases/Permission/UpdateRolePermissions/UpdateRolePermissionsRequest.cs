namespace AuthCheck.Application.UseCases.Permission.UpdateRolePermissions;

public class UpdateRolePermissionsRequest
{
    public string RoleId { get; set; } = string.Empty;
    public IEnumerable<int> PermissionIds { get; set; } = [];
}