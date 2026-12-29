using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;

namespace SystemAcApi.Infrastructure.Persistence.Seeders;

public static class TerminalMarcacionSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken ct = default)
    {
        var existing = await dbContext.TerminalesMarcacion
            .FirstOrDefaultAsync(x => x.Id == 1L || x.Codigo == "TERM-001", ct);

        if (existing is null)
        {
            dbContext.TerminalesMarcacion.Add(new TerminalMarcacion
            {
                Id = 1L,
                Codigo = "TERM-001",
                Nombre = "Terminal Principal",
                Ubicacion = "Sede Principal · Lima, PE",
                OperacionId = 1L,
                Activo = true
            });

            await dbContext.SaveChangesAsync(ct);

            if (dbContext.Database.IsNpgsql())
            {
                await dbContext.Database.ExecuteSqlRawAsync(
                    "SELECT setval(pg_get_serial_sequence('system_ac.terminal_marcacion', 'Id'), GREATEST(COALESCE(MAX(\"Id\"), 1), 1)) FROM system_ac.terminal_marcacion;",
                    ct);
            }
        }
    }
}
