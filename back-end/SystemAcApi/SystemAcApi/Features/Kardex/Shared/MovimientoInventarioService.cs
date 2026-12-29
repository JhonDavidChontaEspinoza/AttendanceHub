using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Kardex.Shared;

public sealed record LineaMovimientoInput(long ProductoId, decimal Cantidad, decimal? CostoUnitario);

public class MovimientoInventarioService(AppDbContext db, IValorizacionService valorizacionService)
{
    public async Task<MovimientoCabecera> RegistrarMovimientoAsync(
        DateTime fecha,
        long tipoMovimientoId,
        long? almacenOrigenId,
        long? almacenDestinoId,
        string documento,
        long? requisicionId,
        IReadOnlyCollection<LineaMovimientoInput> lineas,
        string usuario,
        CancellationToken ct)
    {
        var fechaUtc = fecha.Kind switch
        {
            DateTimeKind.Utc => fecha,
            DateTimeKind.Local => fecha.ToUniversalTime(),
            _ => DateTime.SpecifyKind(fecha, DateTimeKind.Utc)
        };

        await ValidarPeriodoAbierto(fechaUtc, ct);
        if (lineas.Count == 0) throw new InvalidOperationException("Debe registrar al menos una línea.");

        var tipoMovimiento = await db.TiposMovimiento.FirstOrDefaultAsync(x => x.Id == tipoMovimientoId, ct)
            ?? throw new InvalidOperationException("Tipo de movimiento no existe.");

        if (tipoMovimiento.Naturaleza == NaturalezaMovimiento.Neutro)
        {
            throw new InvalidOperationException("La naturaleza NEUTRO no está soportada para inventario.");
        }

        if (tipoMovimiento.Naturaleza == NaturalezaMovimiento.Salida)
        {
            await ValidarStockDisponibleParaSalidaAsync(almacenOrigenId!.Value, lineas, ct);
        }

        var movimiento = new MovimientoCabecera
        {
            Fecha = fechaUtc,
            TipoMovimientoId = tipoMovimientoId,
            AlmacenOrigenId = almacenOrigenId,
            AlmacenDestinoId = almacenDestinoId,
            Documento = documento,
            RequisicionId = requisicionId,
            Estado = EstadoMovimiento.Registrado,
            CreadoPor = usuario
        };
        db.MovimientosCabecera.Add(movimiento);
        await db.SaveChangesAsync(ct);

        foreach (var linea in lineas)
        {
            if (tipoMovimiento.Naturaleza == NaturalezaMovimiento.Entrada)
            {
                await AplicarEntrada(movimiento, linea, almacenDestinoId ?? almacenOrigenId!.Value, usuario, ct);
            }
            else if (tipoMovimiento.Naturaleza == NaturalezaMovimiento.Salida)
            {
                await AplicarSalida(movimiento, linea, almacenOrigenId!.Value, usuario, ct);
            }
            else
            {
                throw new InvalidOperationException("La naturaleza NEUTRO no está soportada para inventario.");
            }
        }

        await db.SaveChangesAsync(ct);
        return movimiento;
    }

    private async Task AplicarEntrada(MovimientoCabecera movimiento, LineaMovimientoInput linea, long almacenId, string usuario, CancellationToken ct)
    {
        var saldo = await ObtenerSaldo(linea.ProductoId, almacenId, ct);
        var resultado = valorizacionService.RegistrarEntrada(saldo.Stock, saldo.CostoPromedio, linea.Cantidad, linea.CostoUnitario ?? 0);
        saldo.Stock = resultado.NuevoStock;
        saldo.CostoPromedio = resultado.NuevoCostoPromedio;
        saldo.ModificadoEn = DateTime.UtcNow;
        saldo.ModificadoPor = usuario;

        db.MovimientosDetalle.Add(new MovimientoDetalle
        {
            MovimientoId = movimiento.Id,
            ProductoId = linea.ProductoId,
            Cantidad = linea.Cantidad,
            CostoUnitario = linea.CostoUnitario ?? 0,
            CostoTotal = decimal.Round(linea.Cantidad * (linea.CostoUnitario ?? 0), 4),
            SaldoResultante = saldo.Stock,
            CostoPromedioResultante = saldo.CostoPromedio,
            CreadoPor = usuario
        });
    }

    private async Task AplicarSalida(MovimientoCabecera movimiento, LineaMovimientoInput linea, long almacenId, string usuario, CancellationToken ct)
    {
        var saldo = await ObtenerSaldo(linea.ProductoId, almacenId, ct);
        if (linea.Cantidad > saldo.Stock)
        {
            var mensaje = await FormatearMensajeStockInsuficienteAsync(linea.ProductoId, saldo.Stock, linea.Cantidad, ct);
            throw new InvalidOperationException(mensaje);
        }

        var resultado = valorizacionService.RegistrarSalida(saldo.Stock, saldo.CostoPromedio, linea.Cantidad);
        saldo.Stock = resultado.NuevoStock;
        saldo.ModificadoEn = DateTime.UtcNow;
        saldo.ModificadoPor = usuario;

        db.MovimientosDetalle.Add(new MovimientoDetalle
        {
            MovimientoId = movimiento.Id,
            ProductoId = linea.ProductoId,
            Cantidad = linea.Cantidad,
            CostoUnitario = saldo.CostoPromedio,
            CostoTotal = resultado.CostoSalida,
            SaldoResultante = saldo.Stock,
            CostoPromedioResultante = saldo.CostoPromedio,
            CreadoPor = usuario
        });
    }

    private async Task<SaldoProductoAlmacen> ObtenerSaldo(long productoId, long almacenId, CancellationToken ct)
    {
        var local = db.SaldosProductoAlmacen.Local.FirstOrDefault(
            x => x.ProductoId == productoId && x.AlmacenId == almacenId);
        if (local is not null)
        {
            return local;
        }

        var saldo = await db.SaldosProductoAlmacen.FirstOrDefaultAsync(
            x => x.ProductoId == productoId && x.AlmacenId == almacenId,
            ct);
        if (saldo is not null)
        {
            return saldo;
        }

        saldo = new SaldoProductoAlmacen
        {
            ProductoId = productoId,
            AlmacenId = almacenId,
            Stock = 0,
            CostoPromedio = 0
        };
        db.SaldosProductoAlmacen.Add(saldo);
        return saldo;
    }

    private async Task ValidarPeriodoAbierto(DateTime fecha, CancellationToken ct)
    {
        var cierre = await db.CierresPeriodo.AsNoTracking().FirstOrDefaultAsync(
            x => x.Anio == fecha.Year
                 && x.Mes == fecha.Month
                 && x.Estado == EstadoCierrePeriodo.Cerrado,
            ct);
        if (cierre is not null)
        {
            throw new InvalidOperationException("No se aceptan movimientos en periodos cerrados.");
        }
    }

    public async Task ValidarStockDisponibleParaSalidaAsync(
        long almacenId,
        IReadOnlyCollection<LineaMovimientoInput> lineas,
        CancellationToken ct)
    {
        var cantidadesPorProducto = new List<(long ProductoId, decimal Solicitado)>();
        var indicePorProducto = new Dictionary<long, int>();

        foreach (var linea in lineas)
        {
            if (indicePorProducto.TryGetValue(linea.ProductoId, out var idx))
            {
                var actual = cantidadesPorProducto[idx];
                cantidadesPorProducto[idx] = (actual.ProductoId, actual.Solicitado + linea.Cantidad);
            }
            else
            {
                indicePorProducto[linea.ProductoId] = cantidadesPorProducto.Count;
                cantidadesPorProducto.Add((linea.ProductoId, linea.Cantidad));
            }
        }

        var productoIds = cantidadesPorProducto.Select(x => x.ProductoId).ToList();
        var saldos = await db.SaldosProductoAlmacen.AsNoTracking()
            .Where(x => x.AlmacenId == almacenId && productoIds.Contains(x.ProductoId))
            .ToDictionaryAsync(x => x.ProductoId, x => x.Stock, ct);

        foreach (var local in db.SaldosProductoAlmacen.Local
            .Where(x => x.AlmacenId == almacenId && productoIds.Contains(x.ProductoId)))
        {
            saldos[local.ProductoId] = local.Stock;
        }

        var faltantesIds = new List<(long ProductoId, decimal Disponible, decimal Solicitado)>();
        foreach (var item in cantidadesPorProducto)
        {
            var disponible = saldos.GetValueOrDefault(item.ProductoId, 0m);
            if (item.Solicitado > disponible)
            {
                faltantesIds.Add((item.ProductoId, disponible, item.Solicitado));
            }
        }

        if (faltantesIds.Count == 0)
        {
            return;
        }

        var missingIds = faltantesIds.Select(x => x.ProductoId).ToList();
        var productos = await db.Productos.AsNoTracking()
            .Where(x => missingIds.Contains(x.Id))
            .Select(x => new
            {
                x.Id,
                x.Nombre,
                UnidadMedida = x.UnidadMedida.CodigoComercial
            })
            .ToDictionaryAsync(x => x.Id, ct);

        var faltantes = faltantesIds.Select(f =>
        {
            productos.TryGetValue(f.ProductoId, out var p);
            return new FaltanteStockItem(
                p?.Nombre ?? $"producto {f.ProductoId}",
                p?.UnidadMedida,
                f.Disponible,
                f.Solicitado);
        }).ToList();

        throw new InvalidOperationException(KardexRules.MensajeStockInsuficiente(faltantes));
    }

    public async Task<string> FormatearMensajeStockInsuficienteAsync(
        long productoId,
        decimal disponible,
        decimal solicitado,
        CancellationToken ct)
    {
        var producto = await db.Productos.AsNoTracking()
            .Where(x => x.Id == productoId)
            .Select(x => new
            {
                x.Nombre,
                UnidadMedida = x.UnidadMedida.CodigoComercial
            })
            .FirstOrDefaultAsync(ct);

        return KardexRules.MensajeStockInsuficiente(
            producto?.Nombre ?? $"producto {productoId}",
            producto?.UnidadMedida,
            disponible,
            solicitado);
    }
}
