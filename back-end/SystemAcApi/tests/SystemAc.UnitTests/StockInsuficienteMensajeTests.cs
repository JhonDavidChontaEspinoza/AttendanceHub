using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Features.Kardex.Shared;
using SystemAcApi.Infrastructure.Persistence;
using Xunit;
using TransferenciaCommand = SystemAcApi.Features.Kardex.RegistrarTransferencia.Command;
using TransferenciaHandler = SystemAcApi.Features.Kardex.RegistrarTransferencia.Handler;

namespace SystemAc.UnitTests;

public class StockInsuficienteMensajeTests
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
    public async Task RegistrarMovimientoAsync_SalidaSinStock_IncluyeProductoUdmYDosDecimales()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var udm = new UnidadMedida { CodigoSunat = "KGM", CodigoComercial = "KG", Nombre = "Kilogramo", Activo = true };
            var cat = new Categoria { Nombre = "Verduras", Activo = true };
            var alm = new Almacen { Nombre = "Principal", CodigoSunat = "001", Activo = true };
            var tipoSalida = new TipoMovimiento { Codigo = "SALIDA_DESPACHO", Nombre = "Despacho", Naturaleza = NaturalezaMovimiento.Salida, Activo = true };

            db.UnidadesMedida.Add(udm);
            db.Categorias.Add(cat);
            db.Almacenes.Add(alm);
            db.TiposMovimiento.Add(tipoSalida);
            await db.SaveChangesAsync();

            var prod = new Producto
            {
                Codigo = "001",
                Nombre = "KION",
                PrecioReferencia = 5m,
                UnidadMedidaId = udm.Id,
                CategoriaId = cat.Id,
                Activo = true
            };
            db.Productos.Add(prod);
            await db.SaveChangesAsync();

            db.SaldosProductoAlmacen.Add(new SaldoProductoAlmacen
            {
                ProductoId = prod.Id,
                AlmacenId = alm.Id,
                Stock = 2.0000m,
                CostoPromedio = 5m,
                Activo = true
            });
            await db.SaveChangesAsync();

            var service = new MovimientoInventarioService(db, new ValorizacionService());

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.RegistrarMovimientoAsync(
                    new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc),
                    tipoSalida.Id,
                    alm.Id,
                    null,
                    "REQ-1",
                    null,
                    [new LineaMovimientoInput(prod.Id, 5.0000m, null)],
                    "jchonta",
                    CancellationToken.None));

            Assert.Equal("Stock insuficiente para KION. Disponible: 2.00 kg, solicitado: 5.00 kg.", ex.Message);
        }
    }

    [Fact]
    public async Task Transferencia_SinStock_IncluyeProductoUdmYDosDecimales()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var udm = new UnidadMedida { CodigoSunat = "KGM", CodigoComercial = "KG", Nombre = "Kilogramo", Activo = true };
            var cat = new Categoria { Nombre = "Verduras", Activo = true };
            var almOrigen = new Almacen { Nombre = "Principal", CodigoSunat = "001", Activo = true };
            var almDestino = new Almacen { Nombre = "Secundario", CodigoSunat = "002", Activo = true };
            var tipoSalida = new TipoMovimiento { Codigo = "TRANSFERENCIA_SALIDA", Nombre = "Transf. Salida", Naturaleza = NaturalezaMovimiento.Salida, Activo = true };
            var tipoEntrada = new TipoMovimiento { Codigo = "TRANSFERENCIA_ENTRADA", Nombre = "Transf. Entrada", Naturaleza = NaturalezaMovimiento.Entrada, Activo = true };

            db.UnidadesMedida.Add(udm);
            db.Categorias.Add(cat);
            db.Almacenes.AddRange(almOrigen, almDestino);
            db.TiposMovimiento.AddRange(tipoSalida, tipoEntrada);
            await db.SaveChangesAsync();

            var prod = new Producto
            {
                Codigo = "001",
                Nombre = "KION",
                PrecioReferencia = 5m,
                UnidadMedidaId = udm.Id,
                CategoriaId = cat.Id,
                Activo = true
            };
            db.Productos.Add(prod);
            await db.SaveChangesAsync();

            db.SaldosProductoAlmacen.Add(new SaldoProductoAlmacen
            {
                ProductoId = prod.Id,
                AlmacenId = almOrigen.Id,
                Stock = 1.256m,
                CostoPromedio = 5m,
                Activo = true
            });
            await db.SaveChangesAsync();

            var service = new MovimientoInventarioService(db, new ValorizacionService());
            var handler = new TransferenciaHandler(db, service);

            var res = await handler.ExecuteAsync(
                new TransferenciaCommand(
                    new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc),
                    almOrigen.Id,
                    almDestino.Id,
                    "TRF-1",
                    [new LineaTransferenciaInput(prod.Id, 3.5m)]),
                CancellationToken.None);

            Assert.False(res.IsSuccess);
            Assert.Equal("Stock insuficiente para KION. Disponible: 1.26 kg, solicitado: 3.50 kg.", res.Message);
        }
    }

    [Fact]
    public async Task RegistrarMovimientoAsync_MultiplesProductosSinStock_ListaTodosLosFaltantes()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var udmKg = new UnidadMedida { CodigoSunat = "KGM", CodigoComercial = "KG", Nombre = "Kilogramo", Activo = true };
            var udmUnd = new UnidadMedida { CodigoSunat = "NIU", CodigoComercial = "UND", Nombre = "Unidad", Activo = true };
            var cat = new Categoria { Nombre = "Verduras", Activo = true };
            var alm = new Almacen { Nombre = "Principal", CodigoSunat = "001", Activo = true };
            var tipoSalida = new TipoMovimiento { Codigo = "CONSUMO_REQUISICION", Nombre = "Consumo", Naturaleza = NaturalezaMovimiento.Salida, Activo = true };

            db.UnidadesMedida.AddRange(udmKg, udmUnd);
            db.Categorias.Add(cat);
            db.Almacenes.Add(alm);
            db.TiposMovimiento.Add(tipoSalida);
            await db.SaveChangesAsync();

            var p1 = new Producto { Codigo = "001", Nombre = "KION", PrecioReferencia = 5m, UnidadMedidaId = udmKg.Id, CategoriaId = cat.Id, Activo = true };
            var p2 = new Producto { Codigo = "002", Nombre = "CEBOLLA CABEZA BLANCA", PrecioReferencia = 2m, UnidadMedidaId = udmKg.Id, CategoriaId = cat.Id, Activo = true };
            var p3 = new Producto { Codigo = "003", Nombre = "CEBOLLA CABEZA ROJA SELECCIONADO", PrecioReferencia = 3m, UnidadMedidaId = udmKg.Id, CategoriaId = cat.Id, Activo = true };
            var p4 = new Producto { Codigo = "004", Nombre = "ACEITE", PrecioReferencia = 8m, UnidadMedidaId = udmUnd.Id, CategoriaId = cat.Id, Activo = true };
            db.Productos.AddRange(p1, p2, p3, p4);
            await db.SaveChangesAsync();

            db.SaldosProductoAlmacen.AddRange(
                new SaldoProductoAlmacen { ProductoId = p1.Id, AlmacenId = alm.Id, Stock = 100m, CostoPromedio = 5m, Activo = true }, // suficiente
                new SaldoProductoAlmacen { ProductoId = p2.Id, AlmacenId = alm.Id, Stock = 17m, CostoPromedio = 2m, Activo = true },  // falta
                new SaldoProductoAlmacen { ProductoId = p3.Id, AlmacenId = alm.Id, Stock = 23m, CostoPromedio = 3m, Activo = true }   // falta
                // p4 no tiene saldo (0.00 und) -> falta
            );
            await db.SaveChangesAsync();

            var service = new MovimientoInventarioService(db, new ValorizacionService());

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.RegistrarMovimientoAsync(
                    new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc),
                    tipoSalida.Id,
                    alm.Id,
                    alm.Id,
                    "REQ-2",
                    null,
                    [
                        new LineaMovimientoInput(p1.Id, 10m, null),
                        new LineaMovimientoInput(p2.Id, 37m, null),
                        new LineaMovimientoInput(p3.Id, 25m, null),
                        new LineaMovimientoInput(p4.Id, 4m, null),
                    ],
                    "jchonta",
                    CancellationToken.None));

            var esperado =
                "Stock insuficiente para:\n" +
                "• CEBOLLA CABEZA BLANCA (Disponible: 17.00 kg, solicitado: 37.00 kg)\n" +
                "• CEBOLLA CABEZA ROJA SELECCIONADO (Disponible: 23.00 kg, solicitado: 25.00 kg)\n" +
                "• ACEITE (Disponible: 0.00 und, solicitado: 4.00 und)";

            Assert.Equal(esperado, ex.Message);
            Assert.Empty(db.MovimientosCabecera);
        }
    }

    [Fact]
    public async Task Transferencia_MultiplesProductosSinStock_ListaTodosLosFaltantes()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var udmKg = new UnidadMedida { CodigoSunat = "KGM", CodigoComercial = "KG", Nombre = "Kilogramo", Activo = true };
            var cat = new Categoria { Nombre = "Verduras", Activo = true };
            var almOrigen = new Almacen { Nombre = "Principal", CodigoSunat = "001", Activo = true };
            var almDestino = new Almacen { Nombre = "Secundario", CodigoSunat = "002", Activo = true };
            var tipoSalida = new TipoMovimiento { Codigo = "TRANSFERENCIA_SALIDA", Nombre = "Transf. Salida", Naturaleza = NaturalezaMovimiento.Salida, Activo = true };
            var tipoEntrada = new TipoMovimiento { Codigo = "TRANSFERENCIA_ENTRADA", Nombre = "Transf. Entrada", Naturaleza = NaturalezaMovimiento.Entrada, Activo = true };

            db.UnidadesMedida.Add(udmKg);
            db.Categorias.Add(cat);
            db.Almacenes.AddRange(almOrigen, almDestino);
            db.TiposMovimiento.AddRange(tipoSalida, tipoEntrada);
            await db.SaveChangesAsync();

            var p1 = new Producto { Codigo = "001", Nombre = "KION", PrecioReferencia = 5m, UnidadMedidaId = udmKg.Id, CategoriaId = cat.Id, Activo = true };
            var p2 = new Producto { Codigo = "002", Nombre = "CEBOLLA", PrecioReferencia = 2m, UnidadMedidaId = udmKg.Id, CategoriaId = cat.Id, Activo = true };
            db.Productos.AddRange(p1, p2);
            await db.SaveChangesAsync();

            db.SaldosProductoAlmacen.AddRange(
                new SaldoProductoAlmacen { ProductoId = p1.Id, AlmacenId = almOrigen.Id, Stock = 1m, CostoPromedio = 5m, Activo = true },
                new SaldoProductoAlmacen { ProductoId = p2.Id, AlmacenId = almOrigen.Id, Stock = 2m, CostoPromedio = 2m, Activo = true });
            await db.SaveChangesAsync();

            var service = new MovimientoInventarioService(db, new ValorizacionService());
            var handler = new TransferenciaHandler(db, service);

            var res = await handler.ExecuteAsync(
                new TransferenciaCommand(
                    new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc),
                    almOrigen.Id,
                    almDestino.Id,
                    "TRF-2",
                    [
                        new LineaTransferenciaInput(p1.Id, 5m),
                        new LineaTransferenciaInput(p2.Id, 6m),
                    ]),
                CancellationToken.None);

            Assert.False(res.IsSuccess);
            var esperado =
                "Stock insuficiente para:\n" +
                "• KION (Disponible: 1.00 kg, solicitado: 5.00 kg)\n" +
                "• CEBOLLA (Disponible: 2.00 kg, solicitado: 6.00 kg)";
            Assert.Equal(esperado, res.Message);
        }
    }
}
