using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Api;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Kardex.ConsultarFisico;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var desde = NormalizeUtc(query.Desde);
        var hasta = NormalizeUtc(query.Hasta);

        var queryable = dbContext.MovimientosDetalle.AsNoTracking()
            .Where(x => !desde.HasValue || x.Movimiento.Fecha >= desde.Value)
            .Where(x => !hasta.HasValue || x.Movimiento.Fecha <= hasta.Value)
            .Where(x => !query.AlmacenId.HasValue || x.Movimiento.AlmacenOrigenId == query.AlmacenId || x.Movimiento.AlmacenDestinoId == query.AlmacenId)
            .Where(x => !query.ProductoId.HasValue || x.ProductoId == query.ProductoId)
            .OrderBy(x => x.Movimiento.Fecha);

        var paged = await queryable
            .Select(x => new
            {
                x.Movimiento.Fecha,
                Codigo = x.Producto.Codigo,
                Producto = x.Producto.Nombre,
                Naturaleza = x.Movimiento.TipoMovimiento.Naturaleza,
                x.Cantidad,
                x.SaldoResultante,
                Documento = x.Movimiento.Documento,
                CreadoPor = x.Movimiento.CreadoPor
            })
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        var items = paged.Items.Select(x => new KardexFisicoItem(
            x.Fecha,
            x.Codigo,
            x.Producto,
            x.Naturaleza == NaturalezaMovimiento.Entrada ? x.Cantidad : null,
            x.Naturaleza == NaturalezaMovimiento.Salida ? x.Cantidad : null,
            x.SaldoResultante,
            x.Documento,
            x.CreadoPor,
            "Almacenero",
            "Conforme",
            "Sin observaciones"
        )).ToList();

        return Success(new Response(paged.Page, paged.PageSize, paged.Total, items));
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
