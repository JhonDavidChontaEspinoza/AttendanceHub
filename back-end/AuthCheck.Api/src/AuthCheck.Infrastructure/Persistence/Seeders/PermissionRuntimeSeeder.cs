using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Infrastructure.Persistence.Seeders;

public class PermissionRuntimeSeeder(AppDbContext context)
{
    private static readonly Guid SystemAcTenantId = Guid.Parse("de2f3861-34f9-40b4-ab03-8f2a2830a7ab");

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // 0. Asegurar que el tenant System AC exista antes de insertar sus permisos
        if (!await context.Tenants.IgnoreQueryFilters().AnyAsync(t => t.Id == SystemAcTenantId, cancellationToken))
        {
            context.Tenants.Add(new Tenant
            {
                Id = SystemAcTenantId,
                Name = "System AC",
                Code = "SYSTEMAC",
                Domain = "system-ac.local",
                MaxUsers = 100,
                CreatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync(cancellationToken);
        }

        // 1. Obtener la lista completa de permisos a sembrar
        var permissionsToSeed = SystemAcSeeder.GetPermissions()
            //.Concat(ErpZenithPermissionSeeder.GetPermissions())
            //.Concat(InventoryZenithPermissionSeeder.GetPermissions())
            .ToList();

        if (!permissionsToSeed.Any()) return;

        // 2. Obtener todos los permisos que ya existen en la base de datos (ignorando filtros de Tenant)
        var existingPermissions = await context.Permissions
            .IgnoreQueryFilters()
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        // 3. Fase 1: Insertar nuevos permisos y actualizar existentes con ParentId = null temporalmente
        foreach (var p in permissionsToSeed)
        {
            if (existingPermissions.TryGetValue(p.Id, out var existing))
            {
                existing.KeyName = p.KeyName;
                existing.Translations = p.Translations;
                existing.Icon = p.Icon;
                existing.ControlType = p.ControlType;
                existing.Path = p.Path;
                existing.Order = p.Order;
                existing.TenantId = p.TenantId;
                existing.ParentId = null; // temporalmente en null para evitar violaciones al reestructurar
            }
            else
            {
                var newPermission = new Permission
                {
                    Id = p.Id,
                    KeyName = p.KeyName,
                    Translations = p.Translations,
                    Icon = p.Icon,
                    ControlType = p.ControlType,
                    Path = p.Path,
                    Order = p.Order,
                    TenantId = p.TenantId,
                    ParentId = null
                };
                context.Permissions.Add(newPermission);
            }
        }

        // Guardar cambios de la Fase 1
        await context.SaveChangesAsync(cancellationToken);

        // Recargar los permisos para la segunda fase
        var allPermissionsInDb = await context.Permissions
            .IgnoreQueryFilters()
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        // 4. Fase 2: Configurar los ParentId correctos ahora que todos los IDs existen en la BD
        foreach (var p in permissionsToSeed)
        {
            if (allPermissionsInDb.TryGetValue(p.Id, out var existing))
            {
                existing.ParentId = p.ParentId;
            }
        }

        // Guardar cambios de la Fase 2
        await context.SaveChangesAsync(cancellationToken);

        // 5. Bootstrap inicial para BD nueva: rol Admin + usuario admin si el tenant aún no tiene usuarios
        await EnsureInitialAdminForSystemAcAsync(permissionsToSeed, cancellationToken);
    }

    private async Task EnsureInitialAdminForSystemAcAsync(
        IReadOnlyCollection<Permission> permissionsToSeed,
        CancellationToken cancellationToken)
    {
        var hasUsers = await context.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.TenantId == SystemAcTenantId, cancellationToken);
        if (hasUsers) return;

        var adminRole = await context.Roles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.TenantId == SystemAcTenantId && r.NormalizedName == "ADMIN", cancellationToken);

        if (adminRole is null)
        {
            adminRole = new ApplicationRole
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Admin",
                NormalizedName = "ADMIN",
                KeyName = "Admin",
                Translations = new() { { "es", "Administrador" }, { "en", "Administrator" } },
                TenantId = SystemAcTenantId,
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            context.Roles.Add(adminRole);
            await context.SaveChangesAsync(cancellationToken);
        }

        var rolePermSet = context.Set<Dictionary<string, object>>("RolePermission");
        var assignedIds = await rolePermSet
            .Where(rp => (string)rp["RoleId"] == adminRole.Id)
            .Select(rp => (int)rp["PermissionId"])
            .ToListAsync(cancellationToken);
        var assignedSet = assignedIds.ToHashSet();

        foreach (var p in permissionsToSeed.Where(p => !assignedSet.Contains(p.Id)))
        {
            rolePermSet.Add(new Dictionary<string, object>
            {
                ["RoleId"] = adminRole.Id,
                ["PermissionId"] = p.Id
            });
        }

        var passwordHasher = new PasswordHasher<ApplicationUser>();
        var adminUser = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = "admin",
            NormalizedUserName = "ADMIN",
            Email = "admin@systemac.local",
            NormalizedEmail = "ADMIN@SYSTEMAC.LOCAL",
            EmailConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            TenantId = SystemAcTenantId
        };
        adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin123!");

        context.Users.Add(adminUser);
        context.UserRoles.Add(new IdentityUserRole<string>
        {
            UserId = adminUser.Id,
            RoleId = adminRole.Id
        });

        await context.SaveChangesAsync(cancellationToken);
    }
}
