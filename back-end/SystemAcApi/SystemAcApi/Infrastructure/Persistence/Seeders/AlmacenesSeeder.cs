using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;

namespace SystemAcApi.Infrastructure.Persistence.Seeders;

public static class AlmacenesSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken ct = default)
    {
        var items = new[]
        {
            new { Id = 1L, Nombre = "Principal", CodigoSunat = "001" }
        };

        var hasChanges = false;

        foreach (var item in items)
        {
            var existing = await dbContext.Almacenes
                .FirstOrDefaultAsync(x => x.Id == item.Id || x.CodigoSunat == item.CodigoSunat, ct);

            if (existing is null)
            {
                dbContext.Almacenes.Add(new Almacen
                {
                    Id = item.Id,
                    Nombre = item.Nombre,
                    CodigoSunat = item.CodigoSunat,
                    Activo = true
                });
                hasChanges = true;
            }
            else
            {
                var modified = false;

                if (existing.Nombre != item.Nombre)
                {
                    existing.Nombre = item.Nombre;
                    modified = true;
                }

                if (existing.CodigoSunat != item.CodigoSunat)
                {
                    existing.CodigoSunat = item.CodigoSunat;
                    modified = true;
                }

                if (!existing.Activo)
                {
                    existing.Activo = true;
                    modified = true;
                }

                if (modified)
                {
                    hasChanges = true;
                }
            }
        }

        if (hasChanges)
        {
            await dbContext.SaveChangesAsync(ct);

            if (dbContext.Database.IsNpgsql())
            {
                await dbContext.Database.ExecuteSqlRawAsync(
                    "SELECT setval(pg_get_serial_sequence('system_ac.almacen', 'Id'), GREATEST(COALESCE(MAX(\"Id\"), 1), 1)) FROM system_ac.almacen;",
                    ct);
            }
        }
    }
}
