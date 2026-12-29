using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using ResultNet;

namespace AuthCheck.Application.UseCases.User.Update;

public class UpdateUserUseCase(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
{
    public async Task<Result<UserDto>> ExecuteAsync(string id, UpdateUserRequest input)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null)
        {
            return Result.Failure<UserDto>().WithMessage($"Usuario con ID '{id}' no fue encontrado.");
        }

        var existingByName = await userManager.FindByNameAsync(input.UserName);
        if (existingByName != null && existingByName.Id != user.Id)
        {
            return Result.Failure<UserDto>().WithMessage($"El nombre de usuario '{input.UserName}' ya está en uso por otro usuario.");
        }

        var existingByEmail = await userManager.FindByEmailAsync(input.Email);
        if (existingByEmail != null && existingByEmail.Id != user.Id)
        {
            return Result.Failure<UserDto>().WithMessage($"El correo electrónico '{input.Email}' ya está registrado por otro usuario.");
        }

        if (input.Roles != null && input.Roles.Any())
        {
            foreach (var roleName in input.Roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    return Result.Failure<UserDto>().WithMessage($"El rol '{roleName}' no existe.");
                }
            }
        }

        user.UserName = input.UserName;
        user.Email = input.Email;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure<UserDto>().WithMessage($"Error al actualizar el usuario: {errors}");
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        var rolesToRemove = currentRoles.Except(input.Roles ?? Enumerable.Empty<string>()).ToList();
        var rolesToAdd = (input.Roles ?? Enumerable.Empty<string>()).Except(currentRoles).ToList();

        if (rolesToRemove.Any())
        {
            var removeResult = await userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeResult.Succeeded)
            {
                var errors = string.Join(", ", removeResult.Errors.Select(e => e.Description));
                return Result.Failure<UserDto>().WithMessage($"Error al remover roles anteriores: {errors}");
            }
        }

        if (rolesToAdd.Any())
        {
            var addResult = await userManager.AddToRolesAsync(user, rolesToAdd);
            if (!addResult.Succeeded)
            {
                var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                return Result.Failure<UserDto>().WithMessage($"Error al asignar nuevos roles: {errors}");
            }
        }

        if (!string.IsNullOrWhiteSpace(input.Password))
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await userManager.ResetPasswordAsync(user, token, input.Password);
            if (!resetResult.Succeeded)
            {
                var errors = string.Join(", ", resetResult.Errors.Select(e => e.Description));
                return Result.Failure<UserDto>().WithMessage($"Usuario actualizado, pero falló el reseteo de contraseña: {errors}");
            }
        }

        var updatedRoles = await userManager.GetRolesAsync(user);
        var userDto = new UserDto(user.Id, user.UserName, user.Email, updatedRoles);
        return Result.Success(userDto);
    }
}
