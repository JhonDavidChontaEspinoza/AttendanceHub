using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;

namespace SystemAcApi.Infrastructure.Persistence.Seeders;

public static class UnidadesMedidaSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken ct = default)
    {
        var items = new[]
        {
            new { Id = 1L, CodigoSunat = "KGM", CodigoComercial = "KG", Nombre = "Kilogramo" },
            new { Id = 2L, CodigoSunat = "NIU", CodigoComercial = "UND", Nombre = "Unidad" }
        };

        var hasChanges = false;

        foreach (var item in items)
        {
            var existing = await dbContext.UnidadesMedida
                .FirstOrDefaultAsync(x => x.Id == item.Id || x.CodigoSunat == item.CodigoSunat, ct);

            if (existing is null)
            {
                dbContext.UnidadesMedida.Add(new UnidadMedida
                {
                    Id = item.Id,
                    CodigoSunat = item.CodigoSunat,
                    CodigoComercial = item.CodigoComercial,
                    Nombre = item.Nombre,
                    Activo = true
                });
                hasChanges = true;
            }
            else
            {
                var modified = false;
                if (existing.CodigoComercial != item.CodigoComercial && string.IsNullOrWhiteSpace(existing.CodigoComercial))
                {
                    existing.CodigoComercial = item.CodigoComercial;
                    modified = true;
                }
                if (existing.CodigoSunat != item.CodigoSunat && string.IsNullOrWhiteSpace(existing.CodigoSunat))
                {
                    existing.CodigoSunat = item.CodigoSunat;
                    modified = true;
                }
                if (existing.Nombre != item.Nombre && string.IsNullOrWhiteSpace(existing.Nombre))
                {
                    existing.Nombre = item.Nombre;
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
                    "SELECT setval(pg_get_serial_sequence('system_ac.unidad_medida', 'Id'), GREATEST(COALESCE(MAX(\"Id\"), 1), 2)) FROM system_ac.unidad_medida;",
                    ct);
            }
        }
    }
}
