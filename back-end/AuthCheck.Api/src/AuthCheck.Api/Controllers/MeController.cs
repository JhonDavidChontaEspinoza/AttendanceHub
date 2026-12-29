using AuthCheck.Application.UseCases.Me.GetPermissions;
using AuthCheck.Application.UseCases.Me.GetProfile;
using AuthCheck.Application.UseCases.Me.GetRoles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResultNet;
using System.Security.Claims;

namespace AuthCheck.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MeController(
    GetProfileUseCase getProfileUseCase,
    GetMyPermissionsUseCase getMyPermissionsUseCase,
    GetMyRolesUseCase getMyRolesUseCase) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { message = "User not authenticated." });

        var result = await getProfileUseCase.ExecuteAsync(userId);
        if (result.Status == ResultStatus.Failed)
        {
            return NotFound(new { message = result.Message });
        }

        return Ok(result);
    }

    [HttpGet("permissions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPermissions()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { message = "User not authenticated." });

        var result = await getMyPermissionsUseCase.ExecuteAsync(userId);
        if (result.Status == ResultStatus.Failed)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(result);
    }

    [HttpGet("roles")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetRoles()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { message = "User not authenticated." });

        var result = await getMyRolesUseCase.ExecuteAsync(userId);
        if (result.Status == ResultStatus.Failed)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(result);
    }
}
