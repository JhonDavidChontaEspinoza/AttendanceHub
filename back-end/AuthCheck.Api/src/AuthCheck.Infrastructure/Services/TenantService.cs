using AuthCheck.Application.Interfaces;
using AuthCheck.Application.UseCases.Tenant;
using AuthCheck.Domain.Entities;
using AuthCheck.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Infrastructure.Services;

public class TenantService(
    AppDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    ITenantProvider tenantProvider) : ITenantService
{
    private static readonly Guid MasterTenantId = Guid.Parse("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11");

    public async Task<Guid> CreateTenantWithDefaultSeedAsync(
        string name,
        string code,
        string domain,
        string adminEmail,
        string adminPassword,
        CancellationToken cancellationToken)
    {
        // 1. Validar unicidad del Code
        var codeExists = await context.Tenants
            .IgnoreQueryFilters()
            .AnyAsync(t => t.Code == code, cancellationToken);
        if (codeExists)
        {
            throw new InvalidOperationException($"El código de tenant '{code}' ya está registrado.");
        }

        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // 2. Crear el nuevo Tenant
            var newTenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = name,
                Code = code,
                Domain = domain,
                CreatedAt = DateTime.UtcNow
            };

            context.Tenants.Add(newTenant);
            await context.SaveChangesAsync(cancellationToken);

            // Guardamos el tenant del administrador de la plataforma para restaurarlo al final
            var platformAdminTenantId = tenantProvider.TenantId;

            // 3. Cambiar el contexto del TenantProvider temporalmente al nuevo tenant
            tenantProvider.SetTenantId(newTenant.Id);

            // 4. Clonar Permisos del Master Tenant con IDs únicos y jerarquía
            var maxPermissionId = await context.Permissions
                .IgnoreQueryFilters()
                .MaxAsync(p => (int?)p.Id, cancellationToken) ?? 0;

            var masterPermissions = await context.Permissions
                .IgnoreQueryFilters()
                .Where(p => p.TenantId == MasterTenantId)
                .ToListAsync(cancellationToken);

            var idMapping = new Dictionary<int, int>();
            var newPermissions = new List<Permission>();
            var nextId = maxPermissionId + 1;

            // Mapear nuevos IDs y clonar propiedades básicas
            foreach (var temp in masterPermissions)
            {
                var newId = nextId++;
                idMapping[temp.Id] = newId;

                newPermissions.Add(new Permission
                {
                    Id = newId,
                    KeyName = temp.KeyName,
                    Icon = temp.Icon,
                    ControlType = temp.ControlType,
                    Path = temp.Path,
                    Order = temp.Order,
                    TenantId = newTenant.Id
                });
            }

            // Resolver jerarquía (ParentId) usando el mapeo
            for (int i = 0; i < masterPermissions.Count; i++)
            {
                var temp = masterPermissions[i];
                var newPerm = newPermissions[i];
                if (temp.ParentId.HasValue && idMapping.TryGetValue(temp.ParentId.Value, out var newParentId))
                {
                    newPerm.ParentId = newParentId;
                }
            }

            context.Permissions.AddRange(newPermissions);
            await context.SaveChangesAsync(cancellationToken);

            // 5. Crear Roles por Defecto
            var adminRole = new ApplicationRole("Admin")
            {
                TenantId = newTenant.Id,
                Translations = new() { { "es", "Administrador" }, { "en", "Administrator" } }
            };
            var employeeRole = new ApplicationRole("Employee")
            {
                TenantId = newTenant.Id,
                Translations = new() { { "es", "Empleado" }, { "en", "Employee" } }
            };

            var roleResult = await roleManager.CreateAsync(adminRole);
            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new ApplicationException($"Error al crear el rol Admin: {errors}");
            }
            await roleManager.CreateAsync(employeeRole);

            // 6. Asociar todos los permisos creados al rol Admin del nuevo Tenant
            foreach (var permission in newPermissions)
            {
                await context.Database.ExecuteSqlRawAsync(
                    "INSERT INTO auth_check.\"RolePermissions\" (\"RoleId\", \"PermissionId\") VALUES ({0}, {1})",
                    adminRole.Id, permission.Id);
            }

            // 7. Crear el primer usuario administrador para el cliente
            var clientAdminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                TenantId = newTenant.Id
            };

            var userResult = await userManager.CreateAsync(clientAdminUser, adminPassword);
            if (!userResult.Succeeded)
            {
                var errors = string.Join(", ", userResult.Errors.Select(e => e.Description));
                throw new ApplicationException($"Error al crear el usuario Admin: {errors}");
            }

            // Vincular usuario al rol Admin del nuevo tenant
            await userManager.AddToRoleAsync(clientAdminUser, "Admin");

            await transaction.CommitAsync(cancellationToken);

            // Restaurar el contexto del tenant del administrador de la plataforma
            if (platformAdminTenantId.HasValue)
            {
                tenantProvider.SetTenantId(platformAdminTenantId.Value);
            }

            return newTenant.Id;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<IEnumerable<TenantDto>> GetAllTenantsAsync(CancellationToken cancellationToken)
    {
        return await context.Tenants
            .IgnoreQueryFilters()
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TenantDto(t.Id, t.Name, t.Code, t.Domain, t.MaxUsers, t.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<TenantDto?> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await context.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => t.Id == tenantId)
            .Select(t => new TenantDto(t.Id, t.Name, t.Code, t.Domain, t.MaxUsers, t.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> GetUserCountByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await context.Users
            .IgnoreQueryFilters()
            .CountAsync(u => u.TenantId == tenantId, cancellationToken);
    }
}
