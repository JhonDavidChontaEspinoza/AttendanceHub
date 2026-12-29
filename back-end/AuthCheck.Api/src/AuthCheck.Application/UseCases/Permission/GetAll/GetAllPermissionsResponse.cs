using AuthCheck.Application.Dtos;

namespace AuthCheck.Application.UseCases.Permission.GetAll;

public record GetAllPermissionsResponse(IList<PermissionTreeViewDto> Permissions);