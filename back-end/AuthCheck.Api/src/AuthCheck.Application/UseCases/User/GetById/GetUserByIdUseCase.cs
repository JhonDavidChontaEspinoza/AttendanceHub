using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using ResultNet;

namespace AuthCheck.Application.UseCases.User.GetById;

public class GetUserByIdUseCase(UserManager<ApplicationUser> userManager)
{
    public async Task<Result<UserDto>> ExecuteAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null)
        {
            return Result.Failure<UserDto>().WithMessage($"Usuario con ID '{id}' no fue encontrado.");
        }

        var roles = await userManager.GetRolesAsync(user);
        var userDto = new UserDto(user.Id, user.UserName ?? string.Empty, user.Email ?? string.Empty, roles);

        return Result.Success(userDto);
    }
}
