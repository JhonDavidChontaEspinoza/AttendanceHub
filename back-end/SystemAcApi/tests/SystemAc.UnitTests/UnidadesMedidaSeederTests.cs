using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Infrastructure.Persistence;
using SystemAcApi.Infrastructure.Persistence.Seeders;
using Xunit;

namespace SystemAc.UnitTests;

public class UnidadesMedidaSeederTests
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
    public async Task SeedAsync_InsertsInitialUnidadesMedida()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await UnidadesMedidaSeeder.SeedAsync(db);

            var items = await db.UnidadesMedida.OrderBy(x => x.Id).ToListAsync();

            Assert.Equal(2, items.Count);

            Assert.Equal(1, items[0].Id);
            Assert.Equal("KGM", items[0].CodigoSunat);
            Assert.Equal("KG", items[0].CodigoComercial);
            Assert.Equal("Kilogramo", items[0].Nombre);
            Assert.True(items[0].Activo);

            Assert.Equal(2, items[1].Id);
            Assert.Equal("NIU", items[1].CodigoSunat);
            Assert.Equal("UND", items[1].CodigoComercial);
            Assert.Equal("Unidad", items[1].Nombre);
            Assert.True(items[1].Activo);
        }
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await UnidadesMedidaSeeder.SeedAsync(db);
            await UnidadesMedidaSeeder.SeedAsync(db);

            var count = await db.UnidadesMedida.CountAsync();
            Assert.Equal(2, count);
        }
    }
}
