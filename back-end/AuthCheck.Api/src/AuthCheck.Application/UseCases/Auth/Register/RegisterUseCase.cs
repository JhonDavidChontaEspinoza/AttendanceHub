using AuthCheck.Application.Interfaces;
using ResultNet;

namespace AuthCheck.Application.UseCases.Auth.Register;

public class RegisterUseCase(IIdentityService identityService, IPurposeTokenService tokenService)
{
    public async Task<Result<RegisterResponse>> ExecuteAsync(RegisterRequest input)
    {
        // Corrección: ValidateToken es síncrono, no se debe usar await
        var (isValid, principal, error) = await tokenService.ValidateToken(input.Token);
        if (!isValid || principal == null)
        {
            return Result.Failure<RegisterResponse>().WithMessage("Validation failed.");
        }

        // 1. Lógica de validación (podría usarse FluentValidation aquí)
        if (string.IsNullOrWhiteSpace(input.Password))
            return Result.Failure<RegisterResponse>().WithMessage("La contraseña no puede estar vacía.");

        // 2. Ejecutar la operación a través de la abstracción
        var (succeeded, userId, errors) = await identityService.CreateUserAsync(input.UserName, input.Email, input.Password);

        if (!succeeded || string.IsNullOrEmpty(userId))
        {
            return Result.Failure<RegisterResponse>().WithMessage($"Fallo al crear el usuario: {string.Join(", ", errors)}");
        }

        // 3. Asignar roles si el userDataDto es válido
        var userDataDto = await tokenService.GetUserDataFromTokenAsync(input.Token);
        if (userDataDto != null && userDataDto.Roles.Count > 0)
            await identityService.AssignRolesToUserAsync(userId, userDataDto.Roles);

        await tokenService.RevokeTokenAsync(input.Token);

        // 4. Retornar la salida        
        return Result.Success(new RegisterResponse("Usuario creado exitosamente."));
    }
}
