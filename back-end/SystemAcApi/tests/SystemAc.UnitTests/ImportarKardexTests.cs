using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Features.Kardex.Shared;
using SystemAcApi.Infrastructure.Persistence;
using SystemAcApi.Infrastructure.Persistence.Seeders;
using Disponibilidad = SystemAcApi.Features.Productos.ImportarKardex.Disponibilidad;
using Importar = SystemAcApi.Features.Productos.ImportarKardex.Importar;
using Xunit;

namespace SystemAc.UnitTests;

public class ImportarKardexTests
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
    public async Task Disponibilidad_DebePermitir_CuandoBaseEstaVacia()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var handler = new Disponibilidad.Handler(db);
            var result = await handler.ExecuteAsync(new Disponibilidad.Query(), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.True(result.Payload!.PuedeImportar);
            Assert.Equal(0, result.Payload.TotalProductos);
            Assert.Equal(0, result.Payload.TotalMovimientos);
        }
    }

    [Fact]
    public async Task Disponibilidad_DebeBloquear_CuandoExistenProductos()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await CategoriasSeeder.SeedAsync(db);
            await UnidadesMedidaSeeder.SeedAsync(db);

            db.Productos.Add(new Producto
            {
                Codigo = "PROD-001",
                Nombre = "Producto Test",
                CategoriaId = 1,
                UnidadMedidaId = 1,
                PrecioReferencia = 10m
            });
            await db.SaveChangesAsync();

            var handler = new Disponibilidad.Handler(db);
            var result = await handler.ExecuteAsync(new Disponibilidad.Query(), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.False(result.Payload!.PuedeImportar);
            Assert.Equal(1, result.Payload.TotalProductos);
        }
    }

    [Fact]
    public async Task Importar_DebeCrearProductos_CrearUnidadesFaltantes_YGenerarKardexInicial()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await DatabaseSeeder.SeedAllAsync(db);

            var valorizacionService = new ValorizacionService();
            var movimientoService = new MovimientoInventarioService(db, valorizacionService);
            var handler = new Importar.Handler(db, movimientoService);

            var command = new Importar.Command(
                Fecha: new DateTime(2023, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                Documento: "KARDEX-INICIAL",
                Items: new List<Importar.ItemImportarKardex>
                {
                    // Item con stock: Costo = 18, Stock = 2 -> Costo Unitario = 9.00
                    new("001020100000", "KION", "Kg", 2m, 18m),
                    // Item con stock: Costo = 120, Stock = 30 -> Costo Unitario = 4.00
                    new("001020900000", "RABANITO", "Kg", 30m, 120m),
                    // Item con UDM nueva (ej. BDN) y Stock 0 -> Precio referencial por defecto 1.00 sol
                    new("006010100002", "ACEITE DELEITE VEGETAL X 5 LT", "BDN", 0m, 0m),
                    // Item con UDM nueva (ej. MLL) y Stock 0 -> Precio referencial por defecto 1.00 sol
                    new("006030300021", "AZUCAR BLANCA EN SACHET X 5 GR S/LOGO", "MLL", 0m, 0m)
                }
            );

            var result = await handler.ExecuteAsync(command, CancellationToken.None);

            Assert.True(result.IsSuccess, result.Message);
            var response = result.Payload!;

            Assert.Equal(4, response.TotalProductos);
            Assert.Equal(2, response.TotalUnidadesMedidaCreadas); // BDN y MLL
            Assert.Equal(2, response.TotalLineasKardex); // KION y RABANITO
            Assert.Equal(138m, response.TotalValorizado); // 18 + 120 = 138

            // Verificar productos creados en BD
            var kion = await db.Productos.FirstAsync(p => p.Codigo == "001020100000");
            Assert.Equal("KION", kion.Nombre);
            Assert.Equal(9m, kion.PrecioReferencia); // 18 / 2

            var aceite = await db.Productos.Include(p => p.UnidadMedida).FirstAsync(p => p.Codigo == "006010100002");
            Assert.Equal(1.00m, aceite.PrecioReferencia); // 1 sol por defecto al no tener stock
            Assert.Equal("BDN", aceite.UnidadMedida.CodigoComercial);

            // Verificar que el movimiento de entrada se haya creado en kardex
            Assert.NotNull(response.MovimientoId);
            var movimiento = await db.MovimientosCabecera
                .Include(m => m.Detalles)
                .FirstAsync(m => m.Id == response.MovimientoId.Value);

            Assert.Equal(2, movimiento.Detalles.Count);

            // Verificar saldos en almacén
            var saldoKion = await db.SaldosProductoAlmacen.FirstAsync(s => s.ProductoId == kion.Id && s.AlmacenId == 1);
            Assert.Equal(2m, saldoKion.Stock);
            Assert.Equal(9m, saldoKion.CostoPromedio);
        }
    }
}
