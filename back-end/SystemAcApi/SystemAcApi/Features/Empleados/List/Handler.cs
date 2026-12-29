using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Api;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Empleados.List;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var queryable = dbContext.Empleados.AsNoTracking()
            .Where(x => x.Activo);

        IOrderedQueryable<Domain.Entities.Empleado> ordered;
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            ordered = queryable
                .Where(x =>
                    x.NumeroDocumento.ToLower().Contains(search) ||
                    (x.CodigoRfid != null && x.CodigoRfid.ToLower().Contains(search)) ||
                    x.Nombres.ToLower().Contains(search) ||
                    x.Apellidos.ToLower().Contains(search))
                .OrderBy(x => x.Apellidos)
                .ThenBy(x => x.Nombres)
                .ThenBy(x => x.Id);
        }
        else
        {
            ordered = queryable
                .OrderBy(x => x.Apellidos)
                .ThenBy(x => x.Nombres)
                .ThenBy(x => x.Id);
        }

        var paged = await ordered
            .Select(x => new EmpleadoListItem(
                x.Id,
                x.TipoDocumento,
                x.NumeroDocumento,
                x.CodigoRfid,
                x.Nombres,
                x.Apellidos,
                x.Nombres + " " + x.Apellidos,
                x.Cargo,
                x.OperacionId,
                x.Operacion != null ? x.Operacion.Nombre : null,
                x.Activo))
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return Success(new Response(paged.Page, paged.PageSize, paged.Total, paged.Items));
    }
}
