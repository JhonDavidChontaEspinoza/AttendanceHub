using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using AuthCheck.Infrastructure.Persistence.EntityConfig;
using AuthCheck.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AuthCheck.Infrastructure.Persistence;
// Usamos IdentityDbContext para obtener todas las tablas de Identity (Users, Roles, Claims, etc.)
public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    private readonly ITenantProvider? _tenantProvider;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantProvider? tenantProvider = null) : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<QrLoginSession> QrLoginSessions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("auth_check");

        // Personalizar el modelo de Identity (remover índices por defecto)
        IdentityModelCustomization.RemoveDefaultIdentityIndexes(builder);

        // Aplicar configuraciones automáticas mediante reflexión (como TenantConfig, QrLoginSessionConfig, etc.)
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Aplicar manualmente las configuraciones de entidades
        builder.ApplyConfiguration(new PermissionConfig());
        builder.ApplyConfiguration(new ApplicationUserConfig());
        builder.ApplyConfiguration(new ApplicationRoleConfig());

        // Configurar los filtros de consulta globales de manera dinámica referenciando el campo de la clase context
        builder.Entity<Permission>().HasQueryFilter(p => _tenantProvider != null && _tenantProvider.TenantId != null && p.TenantId == _tenantProvider.TenantId);
        builder.Entity<ApplicationUser>().HasQueryFilter(u => _tenantProvider != null && _tenantProvider.TenantId != null && u.TenantId == _tenantProvider.TenantId);
        builder.Entity<ApplicationRole>().HasQueryFilter(r => _tenantProvider != null && _tenantProvider.TenantId != null && r.TenantId == _tenantProvider.TenantId);

        // Sembrado de Datos centralizado y desacoplado
        ModelSeeders.SeedAll(builder);
    }
}
