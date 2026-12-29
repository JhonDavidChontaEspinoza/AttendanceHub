using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Infrastructure.Persistence.Seeders;

public static class ModelSeeders
{
    public static void SeedAll(ModelBuilder builder)
    {
        TenantDataSeeder.Seed(builder);
        IdentityDataSeeder.Seed(builder);
    }
}
