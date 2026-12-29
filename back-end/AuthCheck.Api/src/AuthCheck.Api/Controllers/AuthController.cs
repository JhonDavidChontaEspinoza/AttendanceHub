using AuthCheck.Application.UseCases.Auth.ChangeEmail.ConfirmChange;
using AuthCheck.Application.UseCases.Auth.ChangeEmail.RequestChange;
using AuthCheck.Application.UseCases.Auth.Login;
using AuthCheck.Application.UseCases.Auth.QrConsume;
using AuthCheck.Application.UseCases.Auth.QrCreate;
using AuthCheck.Application.UseCases.Auth.QrStatus;
using AuthCheck.Application.UseCases.Auth.Refresh;
using AuthCheck.Application.UseCases.Auth.Register;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthCheck.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    RegisterUseCase registerUseCase,
    LoginUseCase loginUseCase,
    RequestChangeEmailUseCase requestChangeEmailUseCase,
    ConfirmChangeEmailUseCase confirmChangeEmailUseCase,
    RefreshTokenUseCase refreshTokenUseCase,
    CreateQrLoginSessionUseCase createQrLoginSessionUseCase,
    ConsumeQrLoginSessionUseCase consumeQrLoginSessionUseCase,
    GetQrLoginStatusUseCase getQrLoginStatusUseCase) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest input)
    {
        var output = await registerUseCase.ExecuteAsync(input);
        return Ok(output);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest input)
    {
        LoginResponse? output = await loginUseCase.ExecuteAsync(input);

        if (output == null)
        {
            return Unauthorized(new { message = "Usuario o contraseña inválidos." });
        }

        // Set refresh token as HttpOnly cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = output.RefreshTokenExpiration
        };
        Response.Cookies.Append("refreshToken", output.RefreshToken, cookieOptions);

        var safeOutput = new
        {
            AccessToken = output.AccessToken,
            Expiration = output.Expiration,
            ExpirationInSeconds = output.ExpirationInSeconds,
            Roles = output.Roles,
            Path = output.Path,
            Permissions = output.Permissions,
            Email = output.Email
        };

        return Ok(safeOutput);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
            return Unauthorized(new { message = "Refresh token not found." });

        LoginResponse? output = await refreshTokenUseCase.ExecuteAsync(refreshToken!);

        if (output == null)
            return Unauthorized(new { message = "Invalid or reused refresh token." });

        // Set new refresh token cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = output.RefreshTokenExpiration
        };
        Response.Cookies.Append("refreshToken", output.RefreshToken, cookieOptions);

        var safeOutput = new
        {
            AccessToken = output.AccessToken,
            Expiration = output.Expiration,
            ExpirationInSeconds = output.ExpirationInSeconds,
            Roles = output.Roles,
            Path = output.Path,
            Permissions = output.Permissions,
            Email = output.Email
        };

        return Ok(safeOutput);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("refreshToken");
        return Ok(new { message = "Logged out successfully" });
    }

    [Authorize]
    [HttpPost("qr/create")]
    public async Task<IActionResult> CreateQr()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { message = "User not authenticated." });

        var output = await createQrLoginSessionUseCase.ExecuteAsync(userId);
        return Ok(output);
    }

    [AllowAnonymous]
    [HttpPost("qr/consume")]
    public async Task<IActionResult> ConsumeQr([FromBody] QrConsumeRequest input)
    {
        if (string.IsNullOrWhiteSpace(input.Token))
            return BadRequest(new { message = "Token is required." });

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();

        var output = await consumeQrLoginSessionUseCase.ExecuteAsync(input.Token, ip, userAgent);

        if (output == null)
            return Unauthorized(new { message = "Invalid, expired or consumed token." });

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = output.RefreshTokenExpiration
        };
        Response.Cookies.Append("refreshToken", output.RefreshToken, cookieOptions);

        var safeOutput = new
        {
            AccessToken = output.AccessToken,
            Expiration = output.Expiration,
            ExpirationInSeconds = output.ExpirationInSeconds,
            Roles = output.Roles,
            Path = output.Path,
            Permissions = output.Permissions,
            Email = output.Email
        };

        return Ok(safeOutput);
    }

    [Authorize]
    [HttpGet("qr/status")]
    public async Task<IActionResult> GetQrStatus([FromQuery] string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return BadRequest(new { message = "Token is required." });

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { message = "User not authenticated." });

        var output = await getQrLoginStatusUseCase.ExecuteAsync(token, userId);
        return Ok(output);
    }

    [HttpPost("request-change-email")]
    public async Task<IActionResult> RequestChangeEmail([FromBody] RequestChangeEmailRequest input)
    {
        var result = await requestChangeEmailUseCase.ExecuteAsync(input);
        return Ok(result);
    }

    [HttpPost("confirm-change-email")]
    public async Task<IActionResult> ConfirmChangeEmail([FromBody] ConfirmChangeEmailRequest input)
    {
        var result = await confirmChangeEmailUseCase.ExecuteAsync(input);
        return Ok(result);
    }
}
