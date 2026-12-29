using AuthCheck.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthCheck.Infrastructure.Persistence.EntityConfig;

public class RolePermissionConfig : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        // --- Configuración de la relación Muchos a Muchos: Roles <-> Permisos ---
        // Esto creará automáticamente la tabla de unión "RolePermissions"
        builder.HasMany<Permission>()
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "RolePermission", // Nombre de la tabla de unión
                j => j.HasOne<Permission>().WithMany().HasForeignKey("PermissionId"),
                j => j.HasOne<ApplicationRole>().WithMany().HasForeignKey("RoleId"),
                j =>
                {
                    j.HasKey("RoleId", "PermissionId"); // Clave primaria compuesta
                    j.ToTable("RolePermissions");
                }
            );
    }
}