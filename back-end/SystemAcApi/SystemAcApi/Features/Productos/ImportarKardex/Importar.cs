using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Features.Kardex.Shared;

namespace SystemAcApi.Features.Productos.ImportarKardex.Importar;

public sealed record ItemImportarKardex(
    string Codigo,
    string Descripcion,
    string Udm,
    decimal Stock,
    decimal CostoTotal);

public sealed record Command(
    DateTime Fecha,
    string? Documento,
    List<ItemImportarKardex> Items) : ICommand<IHandlerResponse<Response>>;

public sealed record Response(
    int TotalProductos,
    int TotalUnidadesMedidaCreadas,
    int TotalLineasKardex,
    decimal TotalValorizado,
    long? MovimientoId,
    string Mensaje);

public sealed class Handler(AppDbContext dbContext, MovimientoInventarioService movimientoService) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        if (command.Items is null || command.Items.Count == 0)
        {
            return Error("No se proporcionaron filas para importar.");
        }

        // Regla: Solo si no hay productos ni movimientos
        var totalProductosExistentes = await dbContext.Productos.CountAsync(ct);
        var totalMovimientosExistentes = await dbContext.MovimientosCabecera.CountAsync(ct);

        if (totalProductosExistentes > 0 || totalMovimientosExistentes > 0)
        {
            return Error($"No se puede importar: existen {totalProductosExistentes} producto(s) y {totalMovimientosExistentes} movimiento(s) en la base de datos. Esta operación es de uso único inicial.");
        }

        var fechaUtc = command.Fecha.Kind switch
        {
            DateTimeKind.Utc => command.Fecha,
            DateTimeKind.Local => command.Fecha.ToUniversalTime(),
            _ => DateTime.SpecifyKind(command.Fecha, DateTimeKind.Utc)
        };

        await using var tx = await dbContext.Database.BeginTransactionAsync(ct);

        try
        {
            // 1. Asegurar Almacen ID 1
            var almacen = await dbContext.Almacenes.FirstOrDefaultAsync(x => x.Id == 1L, ct);
            if (almacen is null)
            {
                almacen = new Almacen
                {
                    Id = 1L,
                    Nombre = "Principal",
                    CodigoSunat = "001",
                    Activo = true
                };
                dbContext.Almacenes.Add(almacen);
                await dbContext.SaveChangesAsync(ct);
            }

            // 2. Asegurar Categoria ID 1
            var categoria = await dbContext.Categorias.FirstOrDefaultAsync(x => x.Id == 1L, ct);
            if (categoria is null)
            {
                categoria = new Categoria
                {
                    Id = 1L,
                    Nombre = "General",
                    Descripcion = "Categoría general de productos e insumos",
                    Activo = true
                };
                dbContext.Categorias.Add(categoria);
                await dbContext.SaveChangesAsync(ct);
            }

            // 3. Resolver o crear Unidades de Medida
            var unidadesMedida = await dbContext.UnidadesMedida.ToListAsync(ct);
            var unidadesCreadasCount = 0;

            var distinctUdms = command.Items
                .Select(x => string.IsNullOrWhiteSpace(x.Udm) ? "UND" : x.Udm.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var udm in distinctUdms)
            {
                var encontrada = unidadesMedida.FirstOrDefault(u =>
                    string.Equals(u.CodigoComercial, udm, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(u.CodigoSunat, udm, StringComparison.OrdinalIgnoreCase));

                if (encontrada is null)
                {
                    // Evitar colisión de CodigoSunat si ya existe uno igual
                    var codigoSunat = udm;
                    if (unidadesMedida.Any(u => string.Equals(u.CodigoSunat, codigoSunat, StringComparison.OrdinalIgnoreCase)))
                    {
                        codigoSunat = $"{udm}_COM";
                    }

                    var nueva = new UnidadMedida
                    {
                        CodigoComercial = udm.ToUpper(),
                        CodigoSunat = codigoSunat.ToUpper(),
                        Nombre = udm,
                        Activo = true
                    };
                    dbContext.UnidadesMedida.Add(nueva);
                    unidadesMedida.Add(nueva);
                    unidadesCreadasCount++;
                }
            }

            if (unidadesCreadasCount > 0)
            {
                await dbContext.SaveChangesAsync(ct);
            }

            // 4. Crear Productos
            // Agrupar por código para evitar duplicados en el archivo
            var distinctItems = command.Items
                .Where(x => !string.IsNullOrWhiteSpace(x.Codigo))
                .GroupBy(x => x.Codigo.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();

            var productosNuevos = new List<Producto>();

            foreach (var item in distinctItems)
            {
                var udmStr = string.IsNullOrWhiteSpace(item.Udm) ? "UND" : item.Udm.Trim();
                var unidad = unidadesMedida.First(u =>
                    string.Equals(u.CodigoComercial, udmStr, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(u.CodigoSunat, udmStr, StringComparison.OrdinalIgnoreCase));

                var stock = Math.Max(0m, item.Stock);
                var costoTotal = Math.Max(0m, item.CostoTotal);
                decimal precioReferencia;

                if (stock > 0m)
                {
                    precioReferencia = decimal.Round(costoTotal / stock, 4);
                }
                else
                {
                    precioReferencia = 1.00m; // Valor por defecto especificado por el usuario
                }

                var producto = new Producto
                {
                    Codigo = item.Codigo.Trim(),
                    Nombre = string.IsNullOrWhiteSpace(item.Descripcion) ? item.Codigo.Trim() : item.Descripcion.Trim(),
                    PrecioReferencia = precioReferencia,
                    UnidadMedidaId = unidad.Id,
                    CategoriaId = categoria.Id,
                    Activo = true
                };

                productosNuevos.Add(producto);
            }

            dbContext.Productos.AddRange(productosNuevos);
            await dbContext.SaveChangesAsync(ct);

            // Mapear producto por código para las líneas de kardex
            var productoMap = productosNuevos.ToDictionary(x => x.Codigo, x => x, StringComparer.OrdinalIgnoreCase);

            // 5. Crear movimiento de inventario para productos con stock > 0
            var itemsConStock = distinctItems.Where(x => x.Stock > 0m).ToList();
            long? movimientoId = null;
            var totalValorizado = 0m;

            if (itemsConStock.Count > 0)
            {
                var tipoMovimiento = await dbContext.TiposMovimiento
                    .FirstOrDefaultAsync(x => x.Codigo == "AJUSTE_ENTRADA" || x.Codigo == "COMPRA", ct)
                    ?? throw new InvalidOperationException("No se encontró un tipo de movimiento de Entrada ('AJUSTE_ENTRADA' o 'COMPRA').");

                var lineas = new List<LineaMovimientoInput>();

                foreach (var item in itemsConStock)
                {
                    var prod = productoMap[item.Codigo.Trim()];
                    var cantidad = item.Stock;
                    var costoUnitario = decimal.Round(item.CostoTotal / cantidad, 4);

                    lineas.Add(new LineaMovimientoInput(prod.Id, cantidad, costoUnitario));
                    totalValorizado += decimal.Round(cantidad * costoUnitario, 4);
                }

                var documento = string.IsNullOrWhiteSpace(command.Documento) ? "SALDO-INICIAL" : command.Documento.Trim();

                var movimiento = await movimientoService.RegistrarMovimientoAsync(
                    fechaUtc,
                    tipoMovimiento.Id,
                    almacen.Id,
                    almacen.Id,
                    documento,
                    null,
                    lineas,
                    "importacion-inicial",
                    ct);

                movimientoId = movimiento.Id;
            }

            await tx.CommitAsync(ct);

            return Success(new Response(
                productosNuevos.Count,
                unidadesCreadasCount,
                itemsConStock.Count,
                totalValorizado,
                movimientoId,
                $"Se importaron {productosNuevos.Count} productos ({unidadesCreadasCount} unidades nuevas) y se generó el saldo inicial en Kardex con {itemsConStock.Count} líneas por un total de S/ {totalValorizado:N2}."
            ));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            var inner = ex.InnerException?.Message;
            return Error($"Error al importar el Kardex: {ex.Message}{(inner != null ? $" -> {inner}" : "")}");
        }
    }
}

public static class Endpoint
{
    public static WebApplication MapImportarKardexEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/productos/importar-kardex")
            .WithName("ImportarKardexInicial")
            .WithTags("Productos");

        return app;
    }
}
