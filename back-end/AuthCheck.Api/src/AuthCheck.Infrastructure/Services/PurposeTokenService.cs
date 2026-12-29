using AuthCheck.Application.Dtos;
using AuthCheck.Application.Interfaces;
using AuthCheck.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace AuthCheck.Infrastructure.Services;

public class PurposeTokenService : IPurposeTokenService, IDisposable
{
    private readonly PurposeTokenSettings _settings;
    private readonly SymmetricSecurityKey _signingKey;
    private readonly JwtSecurityTokenHandler _tokenHandler;

    // Diccionario seguro para hilos que guarda los JTI revocados y su fecha de expiración
    private readonly ConcurrentDictionary<string, DateTime> _revokedTokens = new();
    private readonly Timer _cleanupTimer;

    public PurposeTokenService(IOptions<PurposeTokenSettings> settings)
    {
        _settings = settings.Value;
        _signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        _tokenHandler = new JwtSecurityTokenHandler();

        // Inicia un temporizador que limpia tokens expirados cada hora
        _cleanupTimer = new Timer(
            CleanupRevokedTokens,
            null,
            TimeSpan.FromHours(1), // Empezar después de 1 hora
            TimeSpan.FromHours(1)  // Repetir cada 1 hora
        );
    }

    public string GenerateToken(string provider, TimeSpan lifespan, UserDataDto? userDataDto)
    {
        var customDataJson = string.Empty;
        if (userDataDto != null)
            customDataJson = JsonSerializer.Serialize(userDataDto);

        var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Este JTI es clave
                new(JwtRegisteredClaimNames.Iss, _settings.Issuer),
                new(JwtRegisteredClaimNames.Aud, _settings.Audience),
                new("provider", provider),
                // 3. Agrega el JSON como un nuevo claim
                // Usar JsonClaimValueTypes.Json es la clave para que se formatee 
                // como un objeto JSON en el payload final.
                new("userData", customDataJson, JsonClaimValueTypes.Json)
            };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.Add(lifespan),
            SigningCredentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256Signature)
        };

        var token = _tokenHandler.CreateToken(tokenDescriptor);
        return _tokenHandler.WriteToken(token);
    }

    // CAMBIO: Ahora es ValidateTokenAsync
    public Task<(bool IsValid, ClaimsPrincipal? Principal, string? Error)> ValidateToken(string token)
    {
        try
        {
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _settings.Issuer,
                ValidAudience = _settings.Audience,
                IssuerSigningKey = _signingKey,
                ClockSkew = TimeSpan.Zero
            };

            var principal = _tokenHandler.ValidateToken(token, validationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtToken ||
                !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return Task.FromResult<(bool IsValid, ClaimsPrincipal? Principal, string? Error)>((false, null, "Invalid token algorithm."));
            }

            // --- NUEVA VALIDACIÓN (DENYLIST EN MEMORIA) ---
            var jti = principal.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;

            if (string.IsNullOrEmpty(jti))
            {
                return Task.FromResult<(bool IsValid, ClaimsPrincipal? Principal, string? Error)>((false, null, "Token missing JTI (JWT ID)."));
            }

            // Consultamos el diccionario en memoria
            if (_revokedTokens.ContainsKey(jti))
            {
                return Task.FromResult<(bool IsValid, ClaimsPrincipal? Principal, string? Error)>((false, null, "Token has already been used or revoked."));
            }
            // --- FIN NUEVA VALIDACIÓN ---

            return Task.FromResult<(bool IsValid, ClaimsPrincipal? Principal, string? Error)>((true, principal, (string?)null));
        }
        catch (SecurityTokenExpiredException)
        {
            return Task.FromResult<(bool IsValid, ClaimsPrincipal? Principal, string? Error)>((false, null, "Token has expired."));
        }
        catch (Exception ex)
        {
            return Task.FromResult<(bool IsValid, ClaimsPrincipal? Principal, string? Error)>((false, null, $"Invalid token: {ex.Message}"));
        }
    }

    // --- MÉTODO NUEVO SOLICITADO ---
    public Task RevokeTokenAsync(string token)
    {
        try
        {
            var jwtToken = _tokenHandler.ReadJwtToken(token);
            var jti = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;

            if (string.IsNullOrEmpty(jti))
            {
                return Task.CompletedTask;
            }

            // Agregamos el JTI al diccionario en memoria, junto con su fecha de expiración
            _revokedTokens.TryAdd(jti, jwtToken.ValidTo);
        }
        catch (Exception)
        {
            // No relanzar la excepción. Si falla la revocación
            // (ej. token malformado), no debe fallar la operación principal.
        }

        return Task.CompletedTask;
    }

    public async Task<UserDataDto?> GetUserDataFromTokenAsync(string token)
    {
        // 1. Reutiliza tu lógica de validación existente
        var (isValid, principal, error) = await ValidateToken(token);

        if (!isValid || principal == null)
        {
            // El token es inválido, expirado, o revocado.
            // Puedes loggear el 'error' aquí si lo deseas.
            return null;
        }

        // 2. Busca el claim "userData"
        var userDataClaim = principal.Claims.FirstOrDefault(c => c.Type == "userData");

        if (userDataClaim == null)
        {
            // El token es válido, pero no tiene el claim 'userData'.
            return null;
        }

        // 3. Deserializa el JSON del claim
        try
        {
            var options = new JsonSerializerOptions
            {
                // Buena práctica: ser tolerante a mayúsculas/minúsculas
                PropertyNameCaseInsensitive = true
            };

            var userData = JsonSerializer.Deserialize<UserDataDto>(userDataClaim.Value, options);
            return userData;
        }
        catch (JsonException)
        {
            // El claim 'userData' existe pero está malformado.
            return null;
        }
    }

    // --- MÉTODOS AUXILIARES ---
    private void CleanupRevokedTokens(object? state)
    {
        var now = DateTime.UtcNow;

        // Encontramos todos los tokens cuya fecha de expiración ya pasó
        var expiredKeys = _revokedTokens
            .Where(kvp => kvp.Value < now)
            .Select(kvp => kvp.Key)
            .ToList();

        // Los eliminamos del diccionario
        foreach (var key in expiredKeys)
        {
            _revokedTokens.TryRemove(key, out _);
        }
    }

    public void Dispose()
    {
        // Limpiamos el temporizador
        _cleanupTimer?.Dispose();
    }


}