using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;

namespace SystemAcApi.Infrastructure.Persistence.Seeders;

public static class OperacionesCampamentoSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken ct = default)
    {
        var items = new[]
        {
            new { Id = 1L, Codigo = "OPE-001", Nombre = "Campamento Minero Sur" }
        };

        var hasChanges = false;

        foreach (var item in items)
        {
            var existing = await dbContext.OperacionesCampamento
                .FirstOrDefaultAsync(x => x.Id == item.Id || x.Codigo == item.Codigo, ct);

            if (existing is null)
            {
                dbContext.OperacionesCampamento.Add(new OperacionCampamento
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
                    "SELECT setval(pg_get_serial_sequence('system_ac.operacion_campamento', 'Id'), GREATEST(COALESCE(MAX(\"Id\"), 1), 1)) FROM system_ac.operacion_campamento;",
                    ct);
            }
        }
    }
}
