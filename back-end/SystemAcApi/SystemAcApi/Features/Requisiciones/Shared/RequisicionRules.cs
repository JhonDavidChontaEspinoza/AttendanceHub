using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Requisiciones.Shared;

public sealed record ComidaInput(long TipoComidaId, int Raciones);

public sealed record DetalleInput(
    long ProductoId,
    decimal CantidadDesayuno,
    decimal CantidadAlmuerzo,
    decimal CantidadCena,
    decimal CantidadEspecial);

public static class RequisicionRules
{
    public static async Task<(List<RequisicionDetalle> Items, string? Error)> ConstruirDetallesAsync(
        List<DetalleInput> detalles,
        AppDbContext db,
        CancellationToken ct)
    {
        var ids = detalles.Select(x => x.ProductoId).Distinct().ToList();
        var costos = await db.Productos.AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.PrecioReferencia, ct);

        var items = new List<RequisicionDetalle>();
        foreach (var detalle in detalles)
        {
            if (!costos.TryGetValue(detalle.ProductoId, out var costo))
            {
                return ([], $"El producto {detalle.ProductoId} no existe.");
            }

            if (costo <= 0)
            {
                return ([], $"El producto {detalle.ProductoId} no tiene un costo unitario válido.");
            }

            items.Add(new RequisicionDetalle
            {
                ProductoId = detalle.ProductoId,
                CostoUnitario = costo,
                CantidadDesayuno = detalle.CantidadDesayuno,
                CantidadAlmuerzo = detalle.CantidadAlmuerzo,
                CantidadCena = detalle.CantidadCena,
                CantidadEspecial = detalle.CantidadEspecial
            });
        }

        return (items, null);
    }

    public static async Task<decimal?> ObtenerPresupuestoRacionAsync(
        AppDbContext db,
        long operacionId,
        long tipoComidaId,
        DateOnly fechaProduccion,
        CancellationToken ct)
    {
        var fecha = fechaProduccion.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        return await db.PresupuestosRacion.AsNoTracking()
            .Where(x => x.OperacionId == operacionId && x.TipoComidaId == tipoComidaId)
            .Where(x => x.VigenteDesde <= fecha)
            .Where(x => !x.VigenteHasta.HasValue || x.VigenteHasta.Value >= fecha)
            .OrderByDescending(x => x.VigenteDesde)
            .Select(x => (decimal?)x.Monto)
            .FirstOrDefaultAsync(ct);
    }

    public static (bool EsValido, string? Error) ValidarCostosOrdinaria(Requisicion requisicion)
    {
        foreach (var comida in requisicion.Comidas)
        {
            if (comida.Raciones <= 0)
            {
                continue;
            }

            decimal subtotal = 0;
            foreach (var detalle in requisicion.Detalles)
            {
                var cantidad = comida.TipoComidaId switch
                {
                    1 => detalle.CantidadDesayuno,
                    2 => detalle.CantidadAlmuerzo,
                    3 => detalle.CantidadCena,
                    _ => 0
                };
                subtotal += detalle.CostoUnitario * cantidad;
            }

            var costoPorRacion = subtotal / comida.Raciones;
            if (costoPorRacion > comida.PresupuestoRacion)
            {
                return (false, $"El costo por ración ({decimal.Round(costoPorRacion, 4)}) supera el presupuesto ({comida.PresupuestoRacion}) para el tipo de comida {comida.TipoComidaId}.");
            }
        }

        return (true, null);
    }
}
