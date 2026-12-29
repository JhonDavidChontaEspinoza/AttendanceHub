using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Api;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.PresupuestosRacion.List;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var paged = await dbContext.PresupuestosRacion.AsNoTracking()
            .OrderByDescending(x => x.VigenteDesde)
            .Select(x => new PresupuestoListItem(
                x.Id,
                x.OperacionId,
                x.Operacion.Nombre,
                x.TipoComidaId,
                x.TipoComida.Codigo,
                x.Monto,
                x.VigenteDesde,
                x.VigenteHasta))
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return Success(new Response(paged.Page, paged.PageSize, paged.Total, paged.Items));
    }
}
