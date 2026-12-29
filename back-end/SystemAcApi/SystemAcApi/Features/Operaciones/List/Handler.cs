using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Api;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Operaciones.List;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var paged = await dbContext.OperacionesCampamento.AsNoTracking()
            .Where(x => x.Activo)
            .OrderBy(x => x.Id)
            .Select(x => new OperacionListItem(x.Id, x.Codigo, x.Nombre, x.Activo))
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return Success(new Response(paged.Page, paged.PageSize, paged.Total, paged.Items));
    }
}
