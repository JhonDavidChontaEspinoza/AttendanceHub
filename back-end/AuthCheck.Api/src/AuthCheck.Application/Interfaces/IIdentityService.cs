using AuthCheck.Application.Dtos;
using AuthCheck.Application.UseCases.Permission.UpdateRolePermissions;
using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AuthCheck.Application.Interfaces;
// Define las operaciones de identidad que necesitamos, sin acoplarnos a UserManager.
public interface IIdentityService
{
    Task<(bool Succeeded, string? userId, string[] Errors)> CreateUserAsync(string userName, string email, string password);
    Task<(bool Succeeded, Guid UserId, string UserName, string Email)?> FindUserAsync(string userName, string password);
    Task<IList<string>> GetRolesAsync(Guid userId);
    Task<List<PermissionDto>> GetPermissionsByRolesAsync(IList<string> roleNames);
    Task<List<PermissionTreeViewDto>> GetAllPermissionsAsync();
    Task<List<PermissionTreeViewDto>> GetPermissionsByRolIdsAsync(IEnumerable<string> rolIds);
    Task<(bool succeeded, IEnumerable<string> errors)> AssignRolesToUserAsync(string userId, IEnumerable<string> roleIds);
    Task UpdateRolePermissionsAsync(UpdateRolePermissionsRequest input);
    /// <summary>
    /// Genera un token de confirmación de email (Activación)
    /// usará el provider "AccountActivation" (24h)
    /// </summary>
    Task<string> GenerateAccountActivationTokenAsync(ApplicationUser user);

    /// <summary>
    /// Genera un token de reseteo de contraseña
    /// usará el provider "PasswordReset" (1h)
    /// </summary>
    Task<string> GeneratePasswordResetTokenAsync(ApplicationUser user);

    // ... (Métodos para validar los tokens)
    Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token);
    Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string token, string newPassword);

    Task<bool> CheckUserPasswordAsync(string userId, string password);
    Task<string> GenerateChangeEmailTokenAsync(string userId, string newEmail);
    Task<bool> ConfirmChangeEmailAsync(string userId, string newEmail, string token);

    // New: obtener información básica del usuario por id
    Task<(string UserName, string Email)?> GetUserBasicInfoAsync(Guid userId);

    // New: obtener el tenant id de un usuario ignorando los filtros globales
    Task<Guid?> GetUserTenantIdAsync(Guid userId);
}