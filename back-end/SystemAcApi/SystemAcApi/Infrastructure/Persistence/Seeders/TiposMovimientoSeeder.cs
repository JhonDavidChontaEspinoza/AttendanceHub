using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Infrastructure.Persistence.Seeders;

public static class TiposMovimientoSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken ct = default)
    {
        var items = new[]
        {
            new { Id = 1L, Codigo = "COMPRA", Nombre = "COMPRA", Naturaleza = NaturalezaMovimiento.Entrada },
            new { Id = 2L, Codigo = "CONSUMO_REQUISICION", Nombre = "CONSUMO REQUISICION", Naturaleza = NaturalezaMovimiento.Salida },
            new { Id = 3L, Codigo = "AJUSTE_ENTRADA", Nombre = "AJUSTE ENTRADA", Naturaleza = NaturalezaMovimiento.Entrada },
            new { Id = 4L, Codigo = "AJUSTE_SALIDA", Nombre = "AJUSTE SALIDA", Naturaleza = NaturalezaMovimiento.Salida },
            new { Id = 5L, Codigo = "TRANSFERENCIA_SALIDA", Nombre = "TRANSFERENCIA SALIDA", Naturaleza = NaturalezaMovimiento.Salida },
            new { Id = 6L, Codigo = "TRANSFERENCIA_ENTRADA", Nombre = "TRANSFERENCIA ENTRADA", Naturaleza = NaturalezaMovimiento.Entrada }
        };

        var hasChanges = false;

        foreach (var item in items)
        {
            var existing = await dbContext.TiposMovimiento
                .FirstOrDefaultAsync(x => x.Id == item.Id || x.Codigo == item.Codigo, ct);

            if (existing is null)
            {
                dbContext.TiposMovimiento.Add(new TipoMovimiento
                {
                    Id = item.Id,
                    Codigo = item.Codigo,
                    Nombre = item.Nombre,
                    Naturaleza = item.Naturaleza,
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

                if (existing.Naturaleza != item.Naturaleza)
                {
                    existing.Naturaleza = item.Naturaleza;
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
                    "SELECT setval(pg_get_serial_sequence('system_ac.tipo_movimiento', 'Id'), GREATEST(COALESCE(MAX(\"Id\"), 1), 6)) FROM system_ac.tipo_movimiento;",
                    ct);
            }
        }
    }
}
