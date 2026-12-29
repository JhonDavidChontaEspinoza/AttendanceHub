using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Infrastructure.Persistence;
using Xunit;
using CreateHandler = SystemAcApi.Features.Categorias.Create.Handler;
using CreateCommand = SystemAcApi.Features.Categorias.Create.Command;
using UpdateHandler = SystemAcApi.Features.Categorias.Update.Handler;
using UpdateCommand = SystemAcApi.Features.Categorias.Update.Command;
using UpdateInput = SystemAcApi.Features.Categorias.Update.CategoriaInput;

namespace SystemAc.UnitTests;

public class CategoriaAuditTests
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

    [Fact]
    public async Task CreateCategoria_WithAuthenticatedUser_SetsCreadoPorFromClaims()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var currentUser = new FakeCurrentUserService("arturo.velez");
            var handler = new CreateHandler(db, currentUser);

            var response = await handler.ExecuteAsync(new CreateCommand("Verduras", "Hortalizas y verduras"), CancellationToken.None);

            Assert.True(response.IsSuccess);
            var created = await db.Categorias.FirstOrDefaultAsync(x => x.Id == response.Payload!.Id);
            Assert.NotNull(created);
            Assert.Equal("arturo.velez", created.CreadoPor);
            Assert.Equal("Verduras", created.Nombre);
        }
    }

    [Fact]
    public async Task CreateCategoria_WithoutUser_FallsBackToSystem()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var handler = new CreateHandler(db, null);

            var response = await handler.ExecuteAsync(new CreateCommand("Lácteos", null), CancellationToken.None);

            Assert.True(response.IsSuccess);
            var created = await db.Categorias.FirstOrDefaultAsync(x => x.Id == response.Payload!.Id);
            Assert.NotNull(created);
            Assert.Equal("system", created.CreadoPor);
        }
    }

    [Fact]
    public async Task UpdateCategoria_WithAuthenticatedUser_SetsModificadoPorFromClaims()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var createHandler = new CreateHandler(db, new FakeCurrentUserService("creador.inicial"));
            var createRes = await createHandler.ExecuteAsync(new CreateCommand("Carnes", "Carnes rojas"), CancellationToken.None);
            Assert.True(createRes.IsSuccess);

            var updateHandler = new UpdateHandler(db, new FakeCurrentUserService("editor.modificador"));
            var updateRes = await updateHandler.ExecuteAsync(
                new UpdateCommand(createRes.Payload!.Id, new UpdateInput("Carnes y Aves", "Carnes y aves")),
                CancellationToken.None);

            Assert.True(updateRes.IsSuccess);
            var updated = await db.Categorias.FirstOrDefaultAsync(x => x.Id == createRes.Payload!.Id);
            Assert.NotNull(updated);
            Assert.Equal("creador.inicial", updated.CreadoPor);
            Assert.Equal("editor.modificador", updated.ModificadoPor);
            Assert.NotNull(updated.ModificadoEn);
            Assert.Equal("Carnes y Aves", updated.Nombre);
        }
    }

    [Fact]
    public async Task UpdateCategoria_WithoutUser_FallsBackToSystem()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var createHandler = new CreateHandler(db, new FakeCurrentUserService("creador.inicial"));
            var createRes = await createHandler.ExecuteAsync(new CreateCommand("Bebidas", null), CancellationToken.None);
            Assert.True(createRes.IsSuccess);

            var updateHandler = new UpdateHandler(db, null);
            var updateRes = await updateHandler.ExecuteAsync(
                new UpdateCommand(createRes.Payload!.Id, new UpdateInput("Bebidas e Infusiones", "Infusiones")),
                CancellationToken.None);

            Assert.True(updateRes.IsSuccess);
            var updated = await db.Categorias.FirstOrDefaultAsync(x => x.Id == createRes.Payload!.Id);
            Assert.NotNull(updated);
            Assert.Equal("creador.inicial", updated.CreadoPor);
            Assert.Equal("system", updated.ModificadoPor);
        }
    }
}
