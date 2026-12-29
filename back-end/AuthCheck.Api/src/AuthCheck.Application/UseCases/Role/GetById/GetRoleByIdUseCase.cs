using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using ResultNet;

namespace AuthCheck.Application.UseCases.Role.GetById;

public class GetRoleByIdUseCase(RoleManager<ApplicationRole> roleManager, ILanguageProvider languageProvider)
{
    public async Task<Result<RoleDto>> ExecuteAsync(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null)
        {
            return Result.Failure<RoleDto>().WithMessage($"No se encontró el rol con ID '{roleId}'.");
        }

        return Result.Success(new RoleDto(
            role.Id, 
            role.KeyName, 
            role.Translations.GetValueOrDefault(languageProvider.CurrentLanguage, role.KeyName)
        ));
    }
}
