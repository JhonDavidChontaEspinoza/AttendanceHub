using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAc.IntegrationTests;

public class PostgreSqlIntegrationSmokeTests : IAsyncLifetime
{
    private PostgreSqlContainer? _postgres;

    public async Task InitializeAsync()
    {
        _postgres = new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("systemac_test")
            .WithUsername("systemac")
            .WithPassword("systemac123")
            .Build();
        await _postgres.StartAsync();
    }

    public async Task DisposeAsync()
    {
        if (_postgres is not null)
        {
            await _postgres.DisposeAsync();
        }
    }

    [Fact(Skip = "Requiere Docker daemon disponible para Testcontainers.")]
    public async Task AppDbContext_DebeAplicarMigracionesEnEsquemaSystemAc()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_postgres!.GetConnectionString())
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.MigrateAsync();

        var count = await db.TiposComida.CountAsync();
        Assert.True(count >= 3);
    }
}
