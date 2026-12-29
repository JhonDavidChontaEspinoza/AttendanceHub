using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Infrastructure.Persistence;
using SystemAcApi.Infrastructure.Persistence.Seeders;
using Xunit;

namespace SystemAc.UnitTests;

public class TiposComidaSeederTests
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
    public async Task SeedAsync_EnsuresInitialTiposComida()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await TiposComidaSeeder.SeedAsync(db);

            var items = await db.TiposComida.OrderBy(x => x.Id).ToListAsync();

            Assert.Equal(3, items.Count);

            Assert.Equal(1, items[0].Id);
            Assert.Equal("001", items[0].Codigo);
            Assert.Equal("DESAYUNO", items[0].Nombre);
            Assert.True(items[0].Activo);

            Assert.Equal(2, items[1].Id);
            Assert.Equal("002", items[1].Codigo);
            Assert.Equal("ALMUERZO", items[1].Nombre);
            Assert.True(items[1].Activo);

            Assert.Equal(3, items[2].Id);
            Assert.Equal("003", items[2].Codigo);
            Assert.Equal("CENA", items[2].Nombre);
            Assert.True(items[2].Activo);
        }
    }

    [Fact]
    public async Task SeedAsync_UpdatesLegacyCodesToNewCodes()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            // Simulate legacy database with old codes
            var existingItems = await db.TiposComida.ToListAsync();
            foreach (var item in existingItems)
            {
                item.Codigo = item.Nombre; // e.g. "DESAYUNO", "ALMUERZO", "CENA"
            }
            await db.SaveChangesAsync();

            await TiposComidaSeeder.SeedAsync(db);

            var items = await db.TiposComida.OrderBy(x => x.Id).ToListAsync();

            Assert.Equal(3, items.Count);
            Assert.Equal("001", items[0].Codigo);
            Assert.Equal("002", items[1].Codigo);
            Assert.Equal("003", items[2].Codigo);
        }
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await TiposComidaSeeder.SeedAsync(db);
            await TiposComidaSeeder.SeedAsync(db);

            var count = await db.TiposComida.CountAsync();
            Assert.Equal(3, count);
        }
    }

    [Fact]
    public async Task DatabaseSeeder_SeedAllAsync_ExecutesAllSeeders()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await DatabaseSeeder.SeedAllAsync(db);

            var unidades = await db.UnidadesMedida.CountAsync();
            var comidas = await db.TiposComida.CountAsync();
            var movimientos = await db.TiposMovimiento.CountAsync();
            var operaciones = await db.OperacionesCampamento.CountAsync();
            var almacenes = await db.Almacenes.CountAsync();

            Assert.Equal(2, unidades);
            Assert.Equal(3, comidas);
            Assert.Equal(6, movimientos);
            Assert.Equal(1, operaciones);
            Assert.Equal(1, almacenes);
        }
    }
}
