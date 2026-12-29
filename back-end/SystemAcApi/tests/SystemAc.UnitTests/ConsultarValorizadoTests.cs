using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Features.Kardex.ConsultarValorizado;
using SystemAcApi.Infrastructure.Persistence;
using Xunit;

namespace SystemAc.UnitTests;

public class ConsultarValorizadoTests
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
    public async Task ExecuteAsync_ReturnsUmdAndMovimientoEntradaOrSalida()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var udm = new UnidadMedida { CodigoSunat = "KGM", CodigoComercial = "KG", Nombre = "Kilogramo", Activo = true };
            var cat = new Categoria { Nombre = "General", Activo = true };
            var alm = new Almacen { Nombre = "Principal", CodigoSunat = "001", Activo = true };
            var tipoEntrada = new TipoMovimiento { Codigo = "COMPRA", Nombre = "Compra", Naturaleza = NaturalezaMovimiento.Entrada, Activo = true };
            var tipoSalida = new TipoMovimiento { Codigo = "CONSUMO", Nombre = "Consumo", Naturaleza = NaturalezaMovimiento.Salida, Activo = true };

            db.UnidadesMedida.Add(udm);
            db.Categorias.Add(cat);
            db.Almacenes.Add(alm);
            db.TiposMovimiento.AddRange(tipoEntrada, tipoSalida);
            await db.SaveChangesAsync();

            var prod = new Producto
            {
                Codigo = "001020300002",
                Nombre = "PAPA BLANCA",
                PrecioReferencia = 2.0m,
                UnidadMedidaId = udm.Id,
                CategoriaId = cat.Id,
                Activo = true
            };
            db.Productos.Add(prod);
            await db.SaveChangesAsync();

            var mov1 = new MovimientoCabecera
            {
                Fecha = new DateTime(2026, 11, 18, 10, 0, 0, DateTimeKind.Utc),
                TipoMovimientoId = tipoEntrada.Id,
                AlmacenOrigenId = alm.Id,
                AlmacenDestinoId = alm.Id,
                Documento = "B001",
                Estado = EstadoMovimiento.Registrado,
                Activo = true
            };
            var mov2 = new MovimientoCabecera
            {
                Fecha = new DateTime(2026, 11, 19, 10, 0, 0, DateTimeKind.Utc),
                TipoMovimientoId = tipoSalida.Id,
                AlmacenOrigenId = alm.Id,
                AlmacenDestinoId = alm.Id,
                Documento = "S001",
                Estado = EstadoMovimiento.Registrado,
                Activo = true
            };
            db.MovimientosCabecera.AddRange(mov1, mov2);
            await db.SaveChangesAsync();

            db.MovimientosDetalle.AddRange(
                new MovimientoDetalle
                {
                    MovimientoId = mov1.Id,
                    ProductoId = prod.Id,
                    Cantidad = 100m,
                    CostoUnitario = 2m,
                    CostoTotal = 200m,
                    SaldoResultante = 100m,
                    CostoPromedioResultante = 2m,
                    Activo = true
                },
                new MovimientoDetalle
                {
                    MovimientoId = mov2.Id,
                    ProductoId = prod.Id,
                    Cantidad = 20m,
                    CostoUnitario = 2m,
                    CostoTotal = 40m,
                    SaldoResultante = 80m,
                    CostoPromedioResultante = 2m,
                    Activo = true
                });
            await db.SaveChangesAsync();

            var handler = new Handler(db);
            var response = await handler.ExecuteAsync(
                new Query(alm.Id, prod.Id, new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 30, 23, 59, 59, DateTimeKind.Utc)),
                CancellationToken.None);

            Assert.True(response.IsSuccess);
            Assert.NotNull(response.Payload);
            var items = response.Payload.Items.ToList();
            Assert.Equal(2, items.Count);

            Assert.Equal("PAPA BLANCA", items[0].Nombre);
            Assert.Equal("KG", items[0].Umd);
            Assert.Equal("Entrada", items[0].Movimiento);

            Assert.Equal("PAPA BLANCA", items[1].Nombre);
            Assert.Equal("KG", items[1].Umd);
            Assert.Equal("Salida", items[1].Movimiento);
        }
    }
}
