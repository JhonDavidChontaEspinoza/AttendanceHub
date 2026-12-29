using AuthCheck.Application.Dtos;
using AuthCheck.Application.Interfaces;
using AuthCheck.Application.UseCases.Permission.UpdateRolePermissions;
using AuthCheck.Domain.Entities;
using AuthCheck.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Infrastructure.Services;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    AppDbContext context,
    ILanguageProvider languageProvider) : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly AppDbContext _context = context;
    private readonly ILanguageProvider _languageProvider = languageProvider;

    public async Task<(bool Succeeded, string? userId, string[] Errors)> CreateUserAsync(string userName, string email, string password)
    {
        var user = new ApplicationUser { UserName = userName, Email = email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, password);
        return (result.Succeeded, user.Id, result.Errors.Select(e => e.Description).ToArray());
    }

    public async Task<(bool Succeeded, Guid UserId, string UserName, string Email)?> FindUserAsync(string userName, string password)
    {
        var user = await _userManager.FindByNameAsync(userName);
        if (user != null && await _userManager.CheckPasswordAsync(user, password))
        {
            return (true, Guid.Parse(user.Id), user.UserName ?? string.Empty, user.Email!);
        }
        return null;
    }

    public async Task<IList<string>> GetRolesAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return new List<string>(); // O lanzar una excepción si prefieres
        }

        var lstRols = await _userManager.GetRolesAsync(user);
        for (int i = 0; i < lstRols.Count; i++)
        {
            lstRols[i] = lstRols[i].ToUpperInvariant();
        }

        return lstRols;
    }

    public async Task<List<PermissionDto>> GetPermissionsByRolesAsync(IList<string> roleNames)
    {
        // 1. Obtener la lista plana de permisos
        var roleIds = await _context.Roles
            .Where(r => roleNames.Contains(r.NormalizedName!))
            .Select(r => r.Id)
            .ToListAsync();

        var flatPermissionsDb = await _context.Set<Dictionary<string, object>>("RolePermission")
            .Where(rp => roleIds.Contains((string)rp["RoleId"]))
            .Join(_context.Permissions,
                  rp => (int)rp["PermissionId"],
                  p => p.Id,
                  (rp, p) => p)
            .Distinct()
            .OrderBy(p => p.Order)
            .ToListAsync();

        // 2. Proyectar y traducir en memoria
        var flatPermissions = flatPermissionsDb.Select(p => new PermissionDto
        {
            PermissionId = p.Id,
            KeyName = p.Translations.GetValueOrDefault(_languageProvider.CurrentLanguage, p.KeyName),
            Icon = p.Icon,
            Path = p.Path,
            ControlType = p.ControlType,
            ParentId = p.ParentId,
            Order = p.Order,
        }).ToList();

        // 3. Construir la jerarquía (árbol) a partir de la lista plana
        var permissionDict = flatPermissions.ToDictionary(p => p.PermissionId);
        var rootPermissions = new List<PermissionDto>();

        foreach (var permission in flatPermissions)
        {
            if (permission.ParentId.HasValue && permissionDict.TryGetValue(permission.ParentId.Value, out var parent))
            {
                parent.Children.Add(permission);
            }
            else
            {
                rootPermissions.Add(permission);
            }
        }

        return rootPermissions;
    }

    public async Task<List<PermissionTreeViewDto>> GetAllPermissionsAsync()
    {
        // 1. Obtener la lista plana de permisos directamente de la base de datos (con filtros del tenant aplicados)
        var flatPermissionsDb = await _context.Permissions
            .OrderBy(p => p.Order)
            .ToListAsync();

        // 2. Proyectar y traducir en memoria
        var flatPermissions = flatPermissionsDb.Select(p => new PermissionTreeViewDto
        {
            Id = p.Id,
            Title = p.Translations.GetValueOrDefault(_languageProvider.CurrentLanguage, p.KeyName),
            Icon = p.Icon,
            ControlType = p.ControlType,
            ParentId = p.ParentId,
            Order = p.Order,
        }).ToList();

        // 3. Construir la jerarquía (árbol) a partir de la lista plana
        var permissionDict = flatPermissions.ToDictionary(p => p.Id);
        var rootPermissions = new List<PermissionTreeViewDto>();

        foreach (var permission in flatPermissions)
        {
            if (permission.ParentId.HasValue && permissionDict.TryGetValue(permission.ParentId.Value, out var parent))
            {
                parent.Children.Add(permission);
            }
            else
            {
                rootPermissions.Add(permission);
            }
        }

        return rootPermissions;
    }

    public async Task<List<PermissionTreeViewDto>> GetPermissionsByRolIdsAsync(IEnumerable<string> rolIds)
    {
        // 1. Obtener la lista plana de permisos
        var flatPermissionsDb = await _context.Set<Dictionary<string, object>>("RolePermission")
            .Where(rp => rolIds.Contains((string)rp["RoleId"]))
            .Join(_context.Permissions,
                  rp => (int)rp["PermissionId"],
                  p => p.Id,
                  (rp, p) => p)
            .Distinct()
            .OrderBy(p => p.Order)
            .ToListAsync();

        // 2. Proyectar y traducir en memoria
        var flatPermissions = flatPermissionsDb.Select(p => new PermissionTreeViewDto
        {
            Id = p.Id,
            Title = p.Translations.GetValueOrDefault(_languageProvider.CurrentLanguage, p.KeyName),
            Icon = p.Icon,
            ControlType = p.ControlType,
            ParentId = p.ParentId,
            Order = p.Order,
        }).ToList();

        // 3. Construir la jerarquía (árbol) a partir de la lista plana
        var permissionDict = flatPermissions.ToDictionary(p => p.Id);
        var rootPermissions = new List<PermissionTreeViewDto>();

        foreach (var permission in flatPermissions)
        {
            if (permission.ParentId.HasValue && permissionDict.TryGetValue(permission.ParentId.Value, out var parent))
                parent.Children.Add(permission);
            else
                rootPermissions.Add(permission);
        }

        return rootPermissions;
    }

    public async Task<(bool succeeded, IEnumerable<string> errors)> AssignRolesToUserAsync(string userId, IEnumerable<string> roleIds)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return (false, new[] { "El usuario no fue encontrado." });
        }

        // El 'UserManager' asigna por *nombre* de rol, no por ID.
        // Primero, debemos convertir los IDs de rol a nombres de rol.
        var roleNames = await _roleManager.Roles
            .Where(r => roleIds.Contains(r.Id) && r.Name != null) // Asumiendo que roleIds es IEnumerable<string>
            .Select(r => r.Name!)
            .ToListAsync();

        if (roleNames == null || !roleNames.Any())
        {
            return (false, new[] { "Ninguno de los roles especificados fue encontrado." });
        }

        // Asigna todos los roles encontrados al usuario
        var result = await _userManager.AddToRolesAsync(user, roleNames);

        if (!result.Succeeded)
        {
            return (false, result.Errors.Select(e => e.Description));
        }

        return (true, Enumerable.Empty<string>());
    }

    // --- IMPLEMENTACIÓN DE GENERACIÓN DE TOKENS ---

    public async Task<string> GenerateAccountActivationTokenAsync(ApplicationUser user)
    {
        // Esto usará automáticamente el provider "AccountActivation"
        return await _userManager.GenerateEmailConfirmationTokenAsync(user);
    }

    public async Task<string> GeneratePasswordResetTokenAsync(ApplicationUser user)
    {
        // Esto usará automáticamente el provider "PasswordReset"
        return await _userManager.GeneratePasswordResetTokenAsync(user);
    }

    // --- IMPLEMENTACIÓN DE VALIDACIÓN ---
    public async Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token)
    {
        return await _userManager.ConfirmEmailAsync(user, token);
    }

    public async Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string token, string newPassword)
    {
        return await _userManager.ResetPasswordAsync(user, token, newPassword);
    }

    public async Task<bool> CheckUserPasswordAsync(string userId, string password)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return false;
        }
        return await _userManager.CheckPasswordAsync(user, password);
    }

    public async Task<string> GenerateChangeEmailTokenAsync(string userId, string newEmail)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            // Debería lanzar una excepción o ser manejado por el caso de uso
            throw new ApplicationException("Usuario no encontrado");
        }
        // El token codifica el userId y el newEmail
        return await _userManager.GenerateChangeEmailTokenAsync(user, newEmail);
    }

    public async Task<bool> ConfirmChangeEmailAsync(string userId, string newEmail, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return false;
        }

        var result = await _userManager.ChangeEmailAsync(user, newEmail, token);

        if (result.Succeeded)
        {
            // Importante: Si el email es el username, también actualízalo.
            // Si tu sistema lo requiere, también actualiza el UserName.
            // await userManager.SetUserNameAsync(user, newEmail);

            // Identity también actualiza el SecurityStamp, lo cual es bueno.
            return true;
        }

        return false;
    }

    public async Task UpdateRolePermissionsAsync(UpdateRolePermissionsRequest input)
    {
        // 1. Iniciar una transacción para asegurar integridad (opcional pero recomendado)
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 2. Buscar los permisos existentes para ese Rol
            // Asumiendo que tu tabla intermedia se mapea a una entidad o "dictionary" shadow property.
            // Si tienes una entidad explícita "RolePermission", usa esa. 
            // Aquí uso la convención común de IdentityUserRole pero adaptada a tu RolePermissionConfig.

            // Opción A: Si tienes una entidad explícita definida en Domain/Entities (Aunque no la vi listada, RolePermissionConfig sugiere que existe o se configura)
            // Asumiré que se accede vía _context.RolePermissions (o similar según tu AppDbContext)

            // Supongamos que tu tabla se llama "RolePermissions" en la BD y tienes un DbSet o acceso a ella.
            // Ejecutamos SQL directo o LINQ para borrar. LINQ es más seguro.

            var existingPermissions = await _context.Database.ExecuteSqlRawAsync(
                "DELETE FROM auth_check.\"RolePermissions\" WHERE \"RoleId\" = {0}", input.RoleId);

            // 3. Insertar los nuevos registros
            if (input.PermissionIds != null && input.PermissionIds.Any())
            {
                foreach (var permissionId in input.PermissionIds)
                {
                    // Insertar usando SQL Raw es a veces más fácil para tablas puramente intermedias (Many-to-Many)
                    // que no tienen entidad C# propia.
                    await _context.Database.ExecuteSqlRawAsync(
                        "INSERT INTO auth_check.\"RolePermissions\" (\"RoleId\", \"PermissionId\") VALUES ({0}, {1})",
                        input.RoleId, permissionId);
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // New: obtener información básica del usuario por id
    public async Task<(string UserName, string Email)?> GetUserBasicInfoAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return null;
        return (user.UserName ?? string.Empty, user.Email ?? string.Empty);
    }

    // New: obtener el tenant id de un usuario ignorando los filtros globales
    public async Task<Guid?> GetUserTenantIdAsync(Guid userId)
    {
        return await _context.Users
            .IgnoreQueryFilters()
            .Where(u => u.Id == userId.ToString())
            .Select(u => (Guid?)u.TenantId)
            .FirstOrDefaultAsync();
    }
}
