namespace AuthCheck.Application.UseCases.Permission.GetPermissionsByRol;

public record GetPermissionsByRolRequest(IEnumerable<string> rolIds);