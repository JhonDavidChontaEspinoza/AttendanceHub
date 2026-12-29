using AuthCheck.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Infrastructure.Persistence.Seeders;

public static class TenantDataSeeder
{
    public static void Seed(ModelBuilder builder)
    {
        builder.Entity<Tenant>().HasData(
            new Tenant
            {
                Id = Guid.Parse("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"),
                Name = "Master Tenant",
                Code = "MASTER",
                Domain = "master.tuapp.com",
                CreatedAt = DateTime.Parse("2025-01-15 10:30:00").ToUniversalTime()
            },
            new Tenant
            {
                Id = Guid.Parse("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"),
                Name = "Distribuidora XYZ",
                Code = "DISTXYZ",
                Domain = "xyz.tuapp.com",
                CreatedAt = DateTime.Parse("2025-02-20 14:45:00").ToUniversalTime()
            }
        );
    }
}
