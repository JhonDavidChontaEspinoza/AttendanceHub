using AuthCheck.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Infrastructure.Persistence.Seeders;

public static class IdentityDataSeeder
{
    public static void Seed(ModelBuilder builder)
    {
        const string ADMIN_ID = "a18be9c0-aa65-4af8-bd17-00bd9344e576";
        const string EMPLOYEE_ID = "20becfd0-80bb-4354-9ed8-62cbc6cc0637";
        const string ROLE_ADMIN_ID = "a18be9c0-aa65-4af8-bd17-00bd9344e575";
        const string ROLE_EMPLOYEE_ID = "40421482-7c0a-4b1b-8059-fadd8902f34e";

        builder.Entity<ApplicationRole>().HasData(
            new ApplicationRole
            {
                Id = ROLE_ADMIN_ID,
                Name = "Admin",
                NormalizedName = "ADMIN",
                KeyName = "Admin",
                Translations = new() { { "es", "Administrador" }, { "en", "Administrator" } },
                TenantId = System.Guid.Parse("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11")
            },
            new ApplicationRole
            {
                Id = ROLE_EMPLOYEE_ID,
                Name = "Employee",
                NormalizedName = "EMPLOYEE",
                KeyName = "Employee",
                Translations = new() { { "es", "Empleado" }, { "en", "Employee" } },
                TenantId = System.Guid.Parse("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22")
            }
        );

        builder.Entity<ApplicationUser>().HasData(
            new ApplicationUser
            {
                Id = ADMIN_ID,
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "john.doe.30072025@gmail.com",
                NormalizedEmail = "JOHN.DOE.30072025@GMAIL.COM",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAENJqs4ayom3YUrz2i681mq7VJKxzPOCOt46BbJoBBWk3WNP7AMjew1fKdGgHtvgarw==",
                SecurityStamp = "a18be9c0-aa65-4af8-bd17-00bd9344e577",
                TenantId = System.Guid.Parse("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11")
            },
            new ApplicationUser
            {
                Id = EMPLOYEE_ID,
                UserName = "pgonzales",
                NormalizedUserName = "PGONZALES",
                Email = "jhon_david_chonta@hotmail.com",
                NormalizedEmail = "JHON_DAVID_CHONTA@HOTMAIL.COM",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAENJqs4ayom3YUrz2i681mq7VJKxzPOCOt46BbJoBBWk3WNP7AMjew1fKdGgHtvgarw==",
                SecurityStamp = "a18be9c0-aa65-4af8-bd17-00bd9344e577",
                TenantId = System.Guid.Parse("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22")
            }
        );

        builder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string>
            {
                RoleId = ROLE_ADMIN_ID,
                UserId = ADMIN_ID
            },
            new IdentityUserRole<string>
            {
                RoleId = ROLE_EMPLOYEE_ID,
                UserId = EMPLOYEE_ID
            }
        );
    }
}
