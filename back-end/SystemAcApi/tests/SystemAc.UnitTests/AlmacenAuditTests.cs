using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Infrastructure.Persistence;
using Xunit;
using CreateHandler = SystemAcApi.Features.Almacenes.Create.Handler;
using CreateCommand = SystemAcApi.Features.Almacenes.Create.Command;
using UpdateHandler = SystemAcApi.Features.Almacenes.Update.Handler;
using UpdateCommand = SystemAcApi.Features.Almacenes.Update.Command;
using UpdateInput = SystemAcApi.Features.Almacenes.Update.AlmacenInput;
using DeleteHandler = SystemAcApi.Features.Almacenes.Delete.Handler;
using DeleteCommand = SystemAcApi.Features.Almacenes.Delete.Command;
using ListHandler = SystemAcApi.Features.Almacenes.List.Handler;
using ListQuery = SystemAcApi.Features.Almacenes.List.Query;

namespace SystemAc.UnitTests;

public class AlmacenAuditTests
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
    public async Task CreateAlmacen_WithAuthenticatedUser_SetsCreadoPorFromClaims()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var currentUser = new FakeCurrentUserService("arturo.velez");
            var handler = new CreateHandler(db, currentUser);

            var response = await handler.ExecuteAsync(new CreateCommand("Almacen Principal", "001"), CancellationToken.None);

            Assert.True(response.IsSuccess);
            var created = await db.Almacenes.FirstOrDefaultAsync(x => x.Id == response.Payload!.Id);
            Assert.NotNull(created);
            Assert.Equal("arturo.velez", created.CreadoPor);
            Assert.Equal("Almacen Principal", created.Nombre);
        }
    }

    [Fact]
    public async Task CreateAlmacen_WithoutUser_FallsBackToSystem()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var handler = new CreateHandler(db, null);

            var response = await handler.ExecuteAsync(new CreateCommand("Almacen Secundario", "002"), CancellationToken.None);

            Assert.True(response.IsSuccess);
            var created = await db.Almacenes.FirstOrDefaultAsync(x => x.Id == response.Payload!.Id);
            Assert.NotNull(created);
            Assert.Equal("system", created.CreadoPor);
        }
    }

    [Fact]
    public async Task UpdateAlmacen_WithAuthenticatedUser_SetsModificadoPorFromClaims()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            // Create initial
            var createHandler = new CreateHandler(db, new FakeCurrentUserService("creador.inicial"));
            var createRes = await createHandler.ExecuteAsync(new CreateCommand("Almacen Inicial", "001"), CancellationToken.None);
            Assert.True(createRes.IsSuccess);

            // Update
            var updateHandler = new UpdateHandler(db, new FakeCurrentUserService("editor.modificador"));
            var updateRes = await updateHandler.ExecuteAsync(
                new UpdateCommand(createRes.Payload!.Id, new UpdateInput("Almacen Modificado", "001-A")),
                CancellationToken.None);

            Assert.True(updateRes.IsSuccess);
            var updated = await db.Almacenes.FirstOrDefaultAsync(x => x.Id == createRes.Payload!.Id);
            Assert.NotNull(updated);
            Assert.Equal("creador.inicial", updated.CreadoPor);
            Assert.Equal("editor.modificador", updated.ModificadoPor);
            Assert.NotNull(updated.ModificadoEn);
            Assert.Equal("Almacen Modificado", updated.Nombre);
        }
    }

    [Fact]
    public async Task UpdateAlmacen_WithoutUser_FallsBackToSystem()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            // Create initial
            var createHandler = new CreateHandler(db, new FakeCurrentUserService("creador.inicial"));
            var createRes = await createHandler.ExecuteAsync(new CreateCommand("Almacen Inicial", "001"), CancellationToken.None);
            Assert.True(createRes.IsSuccess);

            // Update without user
            var updateHandler = new UpdateHandler(db, null);
            var updateRes = await updateHandler.ExecuteAsync(
                new UpdateCommand(createRes.Payload!.Id, new UpdateInput("Almacen Modificado 2", "001-B")),
                CancellationToken.None);

            Assert.True(updateRes.IsSuccess);
            var updated = await db.Almacenes.FirstOrDefaultAsync(x => x.Id == createRes.Payload!.Id);
            Assert.NotNull(updated);
            Assert.Equal("creador.inicial", updated.CreadoPor);
            Assert.Equal("system", updated.ModificadoPor);
        }
    }

    [Fact]
    public async Task DeleteAlmacen_SetsActivoFalseAndModificadoPor_AndExcludesFromList()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var createHandler = new CreateHandler(db, new FakeCurrentUserService("admin"));
            var a1 = await createHandler.ExecuteAsync(new CreateCommand("Principal", "001"), CancellationToken.None);
            var a2 = await createHandler.ExecuteAsync(new CreateCommand("Secundario", "002"), CancellationToken.None);
            Assert.True(a1.IsSuccess && a2.IsSuccess);

            var deleteHandler = new DeleteHandler(db, new FakeCurrentUserService("admin.eliminador"));
            var delRes = await deleteHandler.ExecuteAsync(new DeleteCommand(a2.Payload!.Id), CancellationToken.None);
            Assert.True(delRes.IsSuccess);

            var deleted = await db.Almacenes.FirstAsync(x => x.Id == a2.Payload!.Id);
            Assert.False(deleted.Activo);
            Assert.Equal("admin.eliminador", deleted.ModificadoPor);

            var listHandler = new ListHandler(db);
            var listRes = await listHandler.ExecuteAsync(new ListQuery(1, 20), CancellationToken.None);
            Assert.True(listRes.IsSuccess);
            Assert.Equal(1, listRes.Payload!.Total);
            Assert.Single(listRes.Payload.Items);
            Assert.Equal("Principal", listRes.Payload.Items.First().Nombre);
        }
    }
}
