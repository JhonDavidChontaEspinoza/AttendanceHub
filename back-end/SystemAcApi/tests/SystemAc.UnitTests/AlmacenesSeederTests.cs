using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Infrastructure.Persistence;
using SystemAcApi.Infrastructure.Persistence.Seeders;
using Xunit;

namespace SystemAc.UnitTests;

public class AlmacenesSeederTests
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
    public async Task SeedAsync_InsertsInitialAlmacen()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await AlmacenesSeeder.SeedAsync(db);

            var items = await db.Almacenes.OrderBy(x => x.Id).ToListAsync();

            Assert.Single(items);

            Assert.Equal(1, items[0].Id);
            Assert.Equal("Principal", items[0].Nombre);
            Assert.Equal("001", items[0].CodigoSunat);
            Assert.True(items[0].Activo);
        }
    }

    [Fact]
    public async Task SeedAsync_UpdatesExistingAlmacen()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await AlmacenesSeeder.SeedAsync(db);

            var existing = await db.Almacenes.FirstAsync(x => x.Id == 1);
            existing.Nombre = "Nombre Antiguo";
            existing.CodigoSunat = "OLD";
            existing.Activo = false;
            await db.SaveChangesAsync();

            await AlmacenesSeeder.SeedAsync(db);

            var updated = await db.Almacenes.FirstAsync(x => x.Id == 1);
            Assert.Equal("Principal", updated.Nombre);
            Assert.Equal("001", updated.CodigoSunat);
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
            await AlmacenesSeeder.SeedAsync(db);
            await AlmacenesSeeder.SeedAsync(db);

            var count = await db.Almacenes.CountAsync();
            Assert.Equal(1, count);
        }
    }
}
