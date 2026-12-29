using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Api;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Requisiciones.List;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var paged = await dbContext.Requisiciones.AsNoTracking()
            .Where(x => !query.Estado.HasValue || x.Estado == query.Estado)
            .Where(x => !query.Tipo.HasValue || x.Tipo == query.Tipo)
            .OrderByDescending(x => x.FechaSolicitud)
            .Select(x => new RequisicionListItem(
                x.Id,
                x.Tipo,
                x.Estado,
                x.FechaSolicitud,
                x.FechaProduccion,
                x.OperacionId,
                x.Operacion.Nombre,
                x.AprobadoPor,
                x.DespachadoPor))
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return Success(new Response(paged.Page, paged.PageSize, paged.Total, paged.Items));
    }
}
