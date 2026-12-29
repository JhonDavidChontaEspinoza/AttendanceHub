using AuthCheck.Application.UseCases.Auth.PasswordReset.ForgotPassword;
using AuthCheck.Application.UseCases.Auth.PasswordReset.Reset;
using Microsoft.AspNetCore.Mvc;

namespace AuthCheck.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PasswordResetController(
    ForgotPasswordUseCase forgotPasswordUseCase,
    ResetPasswordUseCase resetPasswordUseCase) : ControllerBase
{
    [HttpPost("forgot-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest input, CancellationToken cancellationToken)
    {
        var result = await forgotPasswordUseCase.ExecuteAsync(input, cancellationToken);

        // Siempre devolvemos 200 OK, incluso si el email no existe,
        // para no dar pistas a posibles atacantes.        
        return Ok(result);
    }

    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest input, CancellationToken cancellationToken)
    {
        var result = await resetPasswordUseCase.ExecuteAsync(input, cancellationToken);
        return Ok(result);
    }
}
