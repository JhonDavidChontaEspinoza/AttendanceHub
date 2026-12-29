using AuthCheck.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Infrastructure.Persistence;

public static class IdentityModelCustomization
{
    public static void RemoveDefaultIdentityIndexes(ModelBuilder builder)
    {
        // Remover índice por defecto de Roles (NormalizedName)
        var defaultRoleIndex = builder.Entity<ApplicationRole>().Metadata
            .GetIndexes()
            .FirstOrDefault(i => i.GetDatabaseName() == "RoleNameIndex");
        if (defaultRoleIndex != null)
        {
            builder.Entity<ApplicationRole>().Metadata.RemoveIndex(defaultRoleIndex);
        }

        // Remover índice por defecto de Usuarios (NormalizedUserName)
        var defaultUserIndex = builder.Entity<ApplicationUser>().Metadata
            .GetIndexes()
            .FirstOrDefault(i => i.GetDatabaseName() == "UserNameIndex");
        if (defaultUserIndex != null)
        {
            builder.Entity<ApplicationUser>().Metadata.RemoveIndex(defaultUserIndex);
        }
    }
}
