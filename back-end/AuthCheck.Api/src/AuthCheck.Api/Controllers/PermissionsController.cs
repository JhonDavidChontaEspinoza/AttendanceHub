using AuthCheck.Application.UseCases.Permission.GetAll;
using AuthCheck.Application.UseCases.Permission.GetPermissionsByRol;
using AuthCheck.Application.UseCases.Permission.UpdateRolePermissions;
using Microsoft.AspNetCore.Mvc;

namespace AuthCheck.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PermissionsController(
    GetAllPermissionsUseCase getAllPermissionsUseCase,
    GetPermissionsByRolUseCase getPermissionsByRolUseCase,
    UpdateRolePermissionsUseCase updateRolePermissionsUseCase
    ) : ControllerBase
{

    [HttpGet()]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPermissions()
    {
        var permissions = await getAllPermissionsUseCase.ExecuteAsync();
        return Ok(permissions);
    }

    [HttpGet("by-rolIds")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPermissionsByRol([FromQuery] IEnumerable<string> rolIds)
    {
        var input = new GetPermissionsByRolRequest(rolIds);
        var permissions = await getPermissionsByRolUseCase.ExecuteAsync(input);
        return Ok(permissions);
    }

    [HttpPut("update-role-permissions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateRolePermissions([FromBody] UpdateRolePermissionsRequest input)
    {
        if (string.IsNullOrEmpty(input.RoleId))
            return BadRequest("RoleId es obligatorio.");

        var result = await updateRolePermissionsUseCase.ExecuteAsync(input);
        return Ok(result);
    }
}
