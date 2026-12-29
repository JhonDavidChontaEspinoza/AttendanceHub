using AuthCheck.Application.Dtos;

namespace AuthCheck.Application.UseCases.Permission.GetPermissionsByRol;

public record GetPermissionsByRolResponse(IList<PermissionTreeViewDto> Permissions);