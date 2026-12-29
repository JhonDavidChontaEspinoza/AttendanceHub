using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Infrastructure.Persistence;
using SystemAcApi.Infrastructure.Persistence.Seeders;
using Xunit;

namespace SystemAc.UnitTests;

public class OperacionesCampamentoSeederTests
{
    private static (AppDbContext Context, SqliteConnection Connection) CreateContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        return (context, connection);
    }

    [Fact]
    public async Task SeedAsync_InsertsInitialOperacionCampamento()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await OperacionesCampamentoSeeder.SeedAsync(db);

            var items = await db.OperacionesCampamento.OrderBy(x => x.Id).ToListAsync();

            Assert.Single(items);

            Assert.Equal(1, items[0].Id);
            Assert.Equal("OPE-001", items[0].Codigo);
            Assert.Equal("Campamento Minero Sur", items[0].Nombre);
            Assert.True(items[0].Activo);
        }
    }

    [Fact]
    public async Task SeedAsync_UpdatesExistingOperacionCampamento()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await OperacionesCampamentoSeeder.SeedAsync(db);

            var existing = await db.OperacionesCampamento.FirstAsync(x => x.Id == 1);
            existing.Nombre = "Nombre Antiguo";
            existing.Activo = false;
            await db.SaveChangesAsync();

            await OperacionesCampamentoSeeder.SeedAsync(db);

            var updated = await db.OperacionesCampamento.FirstAsync(x => x.Id == 1);
            Assert.Equal("OPE-001", updated.Codigo);
            Assert.Equal("Campamento Minero Sur", updated.Nombre);
            Assert.True(updated.Activo);
        }
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await OperacionesCampamentoSeeder.SeedAsync(db);
            await OperacionesCampamentoSeeder.SeedAsync(db);

            var count = await db.OperacionesCampamento.CountAsync();
            Assert.Equal(1, count);
        }
    }
}
