using AuthCheck.Application.UseCases.Auth.UserLogin.GetAllForUser;
using AuthCheck.Application.UseCases.Auth.UserLogin.Remove;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCheck.Api.Controllers;

[ApiController]
[Route("api/me/logins")] // Ruta anidada bajo un perfil de usuario, ej: "mi perfil"
[Authorize] // ¡Muy importante! Solo usuarios autenticados pueden gestionar sus logins.
public class UserLoginsController(
    GetUserLoginsUseCase getUserLoginsUseCase,
    RemoveUserLoginUseCase removeUserLoginUseCase) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyLogins()
    {
        // El 'User' aquí es el ClaimsPrincipal del usuario autenticado,
        // inyectado automáticamente por ASP.NET Core.
        var logins = await getUserLoginsUseCase.ExecuteAsync(User);
        return Ok(logins);
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RemoveMyLogin([FromBody] RemoveUserLoginRequest input)
    {
        await removeUserLoginUseCase.ExecuteAsync(User, input);
        return NoContent();
    }
}
