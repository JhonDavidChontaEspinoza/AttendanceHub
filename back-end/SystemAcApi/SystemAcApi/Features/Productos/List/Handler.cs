using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Api;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Productos.List;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var queryable = dbContext.Productos.AsNoTracking()
            .Where(x => x.Activo);

        IOrderedQueryable<Domain.Entities.Producto> ordered;
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            ordered = queryable
                .Where(x =>
                    x.Codigo.ToLower().Contains(search) ||
                    x.Nombre.ToLower().Contains(search))
                .OrderBy(x =>
                    x.Codigo.ToLower().StartsWith(search) ||
                    x.Nombre.ToLower().StartsWith(search) ? 0 : 1)
                .ThenBy(x => x.Nombre)
                .ThenBy(x => x.Id);
        }
        else
        {
            ordered = queryable.OrderBy(x => x.Id);
        }

        var paged = await ordered
            .Select(x => new ProductoListItem(
                x.Id,
                x.Codigo,
                x.Nombre,
                x.PrecioReferencia,
                x.UnidadMedidaId,
                x.UnidadMedida.Nombre,
                x.CategoriaId,
                x.Categoria.Nombre,
                x.Activo))
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return Success(new Response(paged.Page, paged.PageSize, paged.Total, paged.Items));
    }
}
