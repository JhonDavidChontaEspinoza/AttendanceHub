using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ResultNet;

namespace AuthCheck.Application.UseCases.User.GetAll;

public class GetAllUsersUseCase(UserManager<ApplicationUser> userManager)
{
    public async Task<Result<IEnumerable<UserDto>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var users = await userManager.Users.ToListAsync(cancellationToken);
        var userDtos = new List<UserDto>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            userDtos.Add(new UserDto(user.Id, user.UserName ?? string.Empty, user.Email ?? string.Empty, roles));
        }

        return Result.Success<IEnumerable<UserDto>>(userDtos);
    }
}
