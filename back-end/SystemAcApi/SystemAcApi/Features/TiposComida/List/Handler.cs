using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.TiposComida.List;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var items = await dbContext.TiposComida.AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new TipoComidaItem(x.Id, x.Codigo, x.Nombre))
            .ToListAsync(ct);

        return Success(new Response(items));
    }
}
