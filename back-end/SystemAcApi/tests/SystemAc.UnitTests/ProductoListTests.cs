using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Infrastructure.Persistence;
using Xunit;
using ListHandler = SystemAcApi.Features.Productos.List.Handler;
using ListQuery = SystemAcApi.Features.Productos.List.Query;

namespace SystemAc.UnitTests;

public class ProductoListTests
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
    public async Task ListProductos_WithSearch_FiltersByNombreAndCodigoCaseInsensitive()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var um = new UnidadMedida { CodigoSunat = "NIU", CodigoComercial = "Und", Nombre = "Unidad" };
            var cat = new Categoria { Nombre = "Bebidas" };
            db.UnidadesMedida.Add(um);
            db.Categorias.Add(cat);
            await db.SaveChangesAsync();

            for (var i = 1; i <= 105; i++)
            {
                db.Productos.Add(new Producto
                {
                    Codigo = $"000{i:D4}",
                    Nombre = $"Producto Generico {i}",
                    PrecioReferencia = 1.00m,
                    UnidadMedidaId = um.Id,
                    CategoriaId = cat.Id
                });
            }

            db.Productos.Add(new Producto
            {
                Codigo = "001020100001",
                Nombre = "Agua San Mateo",
                PrecioReferencia = 2.20m,
                UnidadMedidaId = um.Id,
                CategoriaId = cat.Id
            });

            await db.SaveChangesAsync();

            var handler = new ListHandler(db);

            var byName = await handler.ExecuteAsync(new ListQuery(Page: 1, PageSize: 20, Search: "  agua "), CancellationToken.None);
            Assert.True(byName.IsSuccess);
            Assert.Equal(1, byName.Payload!.Total);
            Assert.Single(byName.Payload.Items);
            Assert.Equal("Agua San Mateo", byName.Payload.Items.First().Nombre);

            var byCode = await handler.ExecuteAsync(new ListQuery(Page: 1, PageSize: 20, Search: "001020100001"), CancellationToken.None);
            Assert.True(byCode.IsSuccess);
            Assert.Equal(1, byCode.Payload!.Total);
            Assert.Equal("Agua San Mateo", byCode.Payload.Items.First().Nombre);
        }
    }
}
