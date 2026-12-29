using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;

namespace SystemAcApi.Infrastructure.Persistence.Seeders;

public static class TiposComidaSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken ct = default)
    {
        var items = new[]
        {
            new { Id = 1L, Codigo = "001", Nombre = "DESAYUNO" },
            new { Id = 2L, Codigo = "002", Nombre = "ALMUERZO" },
            new { Id = 3L, Codigo = "003", Nombre = "CENA" }
        };

        var hasChanges = false;

        foreach (var item in items)
        {
            var existing = await dbContext.TiposComida
                .FirstOrDefaultAsync(x => x.Id == item.Id || x.Codigo == item.Codigo || x.Nombre.ToUpper() == item.Nombre.ToUpper(), ct);

            if (existing is null)
            {
                dbContext.TiposComida.Add(new TipoComida
                {
                    Id = item.Id,
                    Codigo = item.Codigo,
                    Nombre = item.Nombre,
                    Activo = true
                });
                hasChanges = true;
            }
            else
            {
                var modified = false;

                if (existing.Codigo != item.Codigo)
                {
                    existing.Codigo = item.Codigo;
                    modified = true;
                }

                if (existing.Nombre != item.Nombre)
                {
                    existing.Nombre = item.Nombre;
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
                    "SELECT setval(pg_get_serial_sequence('system_ac.tipo_comida', 'Id'), GREATEST(COALESCE(MAX(\"Id\"), 1), 3)) FROM system_ac.tipo_comida;",
                    ct);
            }
        }
    }
}
