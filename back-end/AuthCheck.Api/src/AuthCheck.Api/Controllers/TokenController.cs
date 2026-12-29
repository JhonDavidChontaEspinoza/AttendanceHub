using AuthCheck.Application.UseCases.Auth.GenerateTokens.Generic;
using AuthCheck.Application.UseCases.Auth.GenerateTokens.ValidateGeneric;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCheck.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TokenController(
    GenerateGenericTokenUseCase generateUseCase,
    ValidateGenericTokenUseCase validateUseCase) : ControllerBase
{
    [HttpPost("generate")]
    //[Authorize(Roles = "Admin")] // <-- Proteger este endpoint
    public async Task<IActionResult> GenerateToken([FromBody] GenerateGenericTokenRequest input)
    {
        var output = await generateUseCase.ExecuteAsync(input);
        return Ok(output);
    }

    [HttpPost("validate")]
    [AllowAnonymous] // O [Authorize] según tu caso de uso
    public async Task<IActionResult> ValidateToken([FromBody] ValidateGenericTokenRequest input)
    {
        var output = await validateUseCase.ExecuteAsync(input);
        if (output is null)
            return BadRequest(output);

        return Ok(output);
    }
}
