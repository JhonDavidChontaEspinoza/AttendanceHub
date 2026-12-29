using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.TiposMovimiento.List;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var items = await dbContext.TiposMovimiento.AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new TipoMovimientoItem(x.Id, x.Codigo, x.Nombre, x.Naturaleza.ToString()))
            .ToListAsync(ct);

        return Success(new Response(items));
    }
}
