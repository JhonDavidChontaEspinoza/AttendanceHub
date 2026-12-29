using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Api;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Kardex.ConsultarValorizado;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var desde = NormalizeUtc(query.Desde);
        var hasta = NormalizeUtc(query.Hasta);

        var paged = await dbContext.MovimientosDetalle.AsNoTracking()
            .Where(x => !desde.HasValue || x.Movimiento.Fecha >= desde.Value)
            .Where(x => !hasta.HasValue || x.Movimiento.Fecha <= hasta.Value)
            .Where(x => !query.AlmacenId.HasValue || x.Movimiento.AlmacenOrigenId == query.AlmacenId || x.Movimiento.AlmacenDestinoId == query.AlmacenId)
            .Where(x => !query.ProductoId.HasValue || x.ProductoId == query.ProductoId)
            .OrderBy(x => x.Movimiento.Fecha)
            .Select(x => new KardexValorizadoItem(
                x.Movimiento.Fecha,
                x.Producto.Codigo,
                x.Producto.Nombre,
                x.Producto.UnidadMedida.CodigoComercial ?? "UND",
                x.Movimiento.TipoMovimiento.Naturaleza == NaturalezaMovimiento.Entrada
                    ? "Entrada"
                    : x.Movimiento.TipoMovimiento.Naturaleza == NaturalezaMovimiento.Salida
                        ? "Salida"
                        : "Neutro",
                x.Cantidad,
                x.CostoUnitario,
                x.CostoTotal,
                x.CostoPromedioResultante))
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return Success(new Response(paged.Page, paged.PageSize, paged.Total, paged.Items));
    }

    private static DateTime? NormalizeUtc(DateTime? value) =>
        value?.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc),
            _ => null
        };
}
