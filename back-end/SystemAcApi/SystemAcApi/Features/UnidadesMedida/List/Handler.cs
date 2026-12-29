using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Api;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.UnidadesMedida.List;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var paged = await dbContext.UnidadesMedida.AsNoTracking()
            .Where(x => x.Activo)
            .OrderBy(x => x.Id)
            .Select(x => new UnidadMedidaListItem(x.Id, x.CodigoSunat, x.CodigoComercial, x.Nombre, x.Activo))
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return Success(new Response(paged.Page, paged.PageSize, paged.Total, paged.Items));
    }
}
