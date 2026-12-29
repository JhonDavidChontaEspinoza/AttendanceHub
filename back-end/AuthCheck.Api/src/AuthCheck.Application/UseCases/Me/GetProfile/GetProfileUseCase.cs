using AuthCheck.Application.UseCases.User;
using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using ResultNet;

namespace AuthCheck.Application.UseCases.Me.GetProfile;

public class GetProfileUseCase(UserManager<ApplicationUser> userManager)
{
    public async Task<Result<UserDto>> ExecuteAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Failure<UserDto>().WithMessage("Usuario no encontrado.");
        }

        var roles = await userManager.GetRolesAsync(user);
        var userDto = new UserDto(user.Id, user.UserName ?? string.Empty, user.Email ?? string.Empty, roles);

        return Result.Success(userDto);
    }
}
