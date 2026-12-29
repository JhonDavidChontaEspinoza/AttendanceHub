using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Infrastructure.Persistence;
using Xunit;
using CreateHandler = SystemAcApi.Features.Productos.Create.Handler;
using CreateCommand = SystemAcApi.Features.Productos.Create.Command;
using UpdateHandler = SystemAcApi.Features.Productos.Update.Handler;
using UpdateCommand = SystemAcApi.Features.Productos.Update.Command;
using UpdateInput = SystemAcApi.Features.Productos.Update.ProductoInput;

namespace SystemAc.UnitTests;

public class ProductoAuditTests
{
    private sealed class FakeCurrentUserService(string? userName, long? userId = null, long? tenantId = null) : ICurrentUserService
    {
        public string? UserName => userName;
        public long? UserId => userId;
        public long? TenantId => tenantId;
    }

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

    private static async Task<(long UnidadId, long CategoriaId)> SeedDependenciesAsync(AppDbContext db)
    {
        var um = new UnidadMedida { CodigoSunat = "KGM", CodigoComercial = "Kg", Nombre = "Kilogramo" };
        var cat = new Categoria { Nombre = "Verduras" };
        db.UnidadesMedida.Add(um);
        db.Categorias.Add(cat);
        await db.SaveChangesAsync();
        return (um.Id, cat.Id);
    }

    [Fact]
    public async Task CreateProducto_WithAuthenticatedUser_SetsCreadoPorFromClaims()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var (umId, catId) = await SeedDependenciesAsync(db);
            var currentUser = new FakeCurrentUserService("arturo.velez");
            var handler = new CreateHandler(db, currentUser);

            var response = await handler.ExecuteAsync(
                new CreateCommand("001020100000", "KION", 9.50m, umId, catId),
                CancellationToken.None);

            Assert.True(response.IsSuccess);
            var created = await db.Productos.FirstOrDefaultAsync(x => x.Id == response.Payload!.Id);
            Assert.NotNull(created);
            Assert.Equal("arturo.velez", created.CreadoPor);
            Assert.Equal("001020100000", created.Codigo);
            Assert.Equal("KION", created.Nombre);
        }
    }

    [Fact]
    public async Task CreateProducto_WithoutUser_FallsBackToSystem()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var (umId, catId) = await SeedDependenciesAsync(db);
            var handler = new CreateHandler(db, null);

            var response = await handler.ExecuteAsync(
                new CreateCommand("001020900000", "RABANITO", 4.00m, umId, catId),
                CancellationToken.None);

            Assert.True(response.IsSuccess);
            var created = await db.Productos.FirstOrDefaultAsync(x => x.Id == response.Payload!.Id);
            Assert.NotNull(created);
            Assert.Equal("system", created.CreadoPor);
        }
    }

    [Fact]
    public async Task UpdateProducto_WithAuthenticatedUser_SetsModificadoPorFromClaims()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var (umId, catId) = await SeedDependenciesAsync(db);
            var createHandler = new CreateHandler(db, new FakeCurrentUserService("creador.inicial"));
            var createRes = await createHandler.ExecuteAsync(
                new CreateCommand("001020100000", "KION", 9.50m, umId, catId),
                CancellationToken.None);
            Assert.True(createRes.IsSuccess);

            var updateHandler = new UpdateHandler(db, new FakeCurrentUserService("editor.modificador"));
            var updateRes = await updateHandler.ExecuteAsync(
                new UpdateCommand(createRes.Payload!.Id, new UpdateInput("001020100000", "KION IMPORTADO", 12.00m, umId, catId)),
                CancellationToken.None);

            Assert.True(updateRes.IsSuccess);
            var updated = await db.Productos.FirstOrDefaultAsync(x => x.Id == createRes.Payload!.Id);
            Assert.NotNull(updated);
            Assert.Equal("creador.inicial", updated.CreadoPor);
            Assert.Equal("editor.modificador", updated.ModificadoPor);
            Assert.NotNull(updated.ModificadoEn);
            Assert.Equal("KION IMPORTADO", updated.Nombre);
            Assert.Equal(12.00m, updated.PrecioReferencia);
        }
    }

    [Fact]
    public async Task UpdateProducto_WithoutUser_FallsBackToSystem()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var (umId, catId) = await SeedDependenciesAsync(db);
            var createHandler = new CreateHandler(db, new FakeCurrentUserService("creador.inicial"));
            var createRes = await createHandler.ExecuteAsync(
                new CreateCommand("001020100000", "KION", 9.50m, umId, catId),
                CancellationToken.None);
            Assert.True(createRes.IsSuccess);

            var updateHandler = new UpdateHandler(db, null);
            var updateRes = await updateHandler.ExecuteAsync(
                new UpdateCommand(createRes.Payload!.Id, new UpdateInput("001020100000", "KION NACIONAL", 8.00m, umId, catId)),
                CancellationToken.None);

            Assert.True(updateRes.IsSuccess);
            var updated = await db.Productos.FirstOrDefaultAsync(x => x.Id == createRes.Payload!.Id);
            Assert.NotNull(updated);
            Assert.Equal("creador.inicial", updated.CreadoPor);
            Assert.Equal("system", updated.ModificadoPor);
        }
    }
}
