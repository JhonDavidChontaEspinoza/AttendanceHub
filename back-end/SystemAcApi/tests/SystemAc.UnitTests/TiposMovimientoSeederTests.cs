using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;
using SystemAcApi.Infrastructure.Persistence.Seeders;
using Xunit;

namespace SystemAc.UnitTests;

public class TiposMovimientoSeederTests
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
    public async Task SeedAsync_InsertsInitialTiposMovimiento()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await TiposMovimientoSeeder.SeedAsync(db);

            var items = await db.TiposMovimiento.OrderBy(x => x.Id).ToListAsync();

            Assert.Equal(6, items.Count);

            Assert.Equal(1, items[0].Id);
            Assert.Equal("COMPRA", items[0].Codigo);
            Assert.Equal("COMPRA", items[0].Nombre);
            Assert.Equal(NaturalezaMovimiento.Entrada, items[0].Naturaleza);
            Assert.True(items[0].Activo);

            Assert.Equal(2, items[1].Id);
            Assert.Equal("CONSUMO_REQUISICION", items[1].Codigo);
            Assert.Equal("CONSUMO REQUISICION", items[1].Nombre);
            Assert.Equal(NaturalezaMovimiento.Salida, items[1].Naturaleza);
            Assert.True(items[1].Activo);

            Assert.Equal(3, items[2].Id);
            Assert.Equal("AJUSTE_ENTRADA", items[2].Codigo);
            Assert.Equal("AJUSTE ENTRADA", items[2].Nombre);
            Assert.Equal(NaturalezaMovimiento.Entrada, items[2].Naturaleza);
            Assert.True(items[2].Activo);

            Assert.Equal(4, items[3].Id);
            Assert.Equal("AJUSTE_SALIDA", items[3].Codigo);
            Assert.Equal("AJUSTE SALIDA", items[3].Nombre);
            Assert.Equal(NaturalezaMovimiento.Salida, items[3].Naturaleza);
            Assert.True(items[3].Activo);

            Assert.Equal(5, items[4].Id);
            Assert.Equal("TRANSFERENCIA_SALIDA", items[4].Codigo);
            Assert.Equal("TRANSFERENCIA SALIDA", items[4].Nombre);
            Assert.Equal(NaturalezaMovimiento.Salida, items[4].Naturaleza);
            Assert.True(items[4].Activo);

            Assert.Equal(6, items[5].Id);
            Assert.Equal("TRANSFERENCIA_ENTRADA", items[5].Codigo);
            Assert.Equal("TRANSFERENCIA ENTRADA", items[5].Nombre);
            Assert.Equal(NaturalezaMovimiento.Entrada, items[5].Naturaleza);
            Assert.True(items[5].Activo);
        }
    }

    [Fact]
    public async Task SeedAsync_UpdatesExistingRecords()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            // Seed first
            await TiposMovimientoSeeder.SeedAsync(db);

            // Modify an entity in DB
            var item = await db.TiposMovimiento.FirstAsync(x => x.Id == 1);
            item.Nombre = "OLD NAME";
            item.Naturaleza = NaturalezaMovimiento.Salida;
            item.Activo = false;
            await db.SaveChangesAsync();

            // Re-seed
            await TiposMovimientoSeeder.SeedAsync(db);

            var updated = await db.TiposMovimiento.FirstAsync(x => x.Id == 1);
            Assert.Equal("COMPRA", updated.Nombre);
            Assert.Equal(NaturalezaMovimiento.Entrada, updated.Naturaleza);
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
            await TiposMovimientoSeeder.SeedAsync(db);
            await TiposMovimientoSeeder.SeedAsync(db);

            var count = await db.TiposMovimiento.CountAsync();
            Assert.Equal(6, count);
        }
    }
}
