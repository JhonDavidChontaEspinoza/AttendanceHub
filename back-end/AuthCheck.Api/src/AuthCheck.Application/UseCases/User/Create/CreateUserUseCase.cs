using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using ResultNet;

namespace AuthCheck.Application.UseCases.User.Create;

public class CreateUserUseCase(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    ITenantProvider tenantProvider,
    ITenantService tenantService)
{
    public async Task<Result<UserDto>> ExecuteAsync(CreateUserRequest input, CancellationToken cancellationToken = default)
    {
        if (!tenantProvider.TenantId.HasValue)
        {
            return Result.Failure<UserDto>()
                .WithCode("tenant_not_resolved")
                .WithMessage("No se ha resuelto el Tenant para esta solicitud.");
        }

        var tenantId = tenantProvider.TenantId.Value;

        var tenant = await tenantService.GetTenantByIdAsync(tenantId, cancellationToken);
        if (tenant is null)
        {
            return Result.Failure<UserDto>()
                .WithCode("tenant_not_found")
                .WithMessage("El tenant especificado no existe.");
        }

        var currentUsersCount = await tenantService.GetUserCountByTenantAsync(tenantId, cancellationToken);
        if (currentUsersCount >= tenant.MaxUsers)
        {
            return Result.Failure<UserDto>()
                .WithCode("max_users_reached")
                .WithMessage($"Se ha alcanzado el límite máximo de {tenant.MaxUsers} usuarios permitidos para este tenant.")
                .WithMataData("maxUsers", tenant.MaxUsers);
        }

        var existingByName = await userManager.FindByNameAsync(input.UserName);
        if (existingByName != null)
        {
            return Result.Failure<UserDto>()
                .WithCode("username_already_exists")
                .WithMessage($"El nombre de usuario '{input.UserName}' ya está en uso.");
        }

        var existingByEmail = await userManager.FindByEmailAsync(input.Email);
        if (existingByEmail != null)
        {
            return Result.Failure<UserDto>()
                .WithCode("email_already_exists")
                .WithMessage($"El correo electrónico '{input.Email}' ya está registrado.");
        }

        if (input.Roles != null && input.Roles.Any())
        {
            foreach (var roleName in input.Roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    return Result.Failure<UserDto>()
                        .WithCode("role_not_found")
                        .WithMessage($"El rol '{roleName}' no existe.");
                }
            }
        }

        var user = new ApplicationUser
        {
            UserName = input.UserName,
            Email = input.Email,
            EmailConfirmed = true,
            TenantId = tenantId
        };

        var result = await userManager.CreateAsync(user, input.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure<UserDto>()
                .WithCode("user_creation_failed")
                .WithMessage($"Error al crear el usuario: {errors}");
        }

        if (input.Roles != null && input.Roles.Any())
        {
            var roleResult = await userManager.AddToRolesAsync(user, input.Roles);
            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                await userManager.DeleteAsync(user);
                return Result.Failure<UserDto>()
                    .WithCode("role_assignment_failed")
                    .WithMessage($"Error al asignar roles al usuario: {errors}");
            }
        }

        var userDto = new UserDto(user.Id, user.UserName, user.Email, input.Roles ?? Enumerable.Empty<string>());
        return Result.Success(userDto);
    }
}
