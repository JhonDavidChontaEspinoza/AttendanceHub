namespace SystemAcApi.Infrastructure.Persistence.Seeders;

public static class DatabaseSeeder
{
    public static async Task SeedAllAsync(AppDbContext dbContext, CancellationToken ct = default)
    {
        await UnidadesMedidaSeeder.SeedAsync(dbContext, ct);
        await TiposComidaSeeder.SeedAsync(dbContext, ct);
        await TiposMovimientoSeeder.SeedAsync(dbContext, ct);
        await OperacionesCampamentoSeeder.SeedAsync(dbContext, ct);
        await AlmacenesSeeder.SeedAsync(dbContext, ct);
        await CategoriasSeeder.SeedAsync(dbContext, ct);
        await TerminalMarcacionSeeder.SeedAsync(dbContext, ct);
    }
}
