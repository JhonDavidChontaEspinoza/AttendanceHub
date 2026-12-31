using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Asistencia.ListarRecientes;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var limite = Math.Clamp(query.Limite, 1, 100);

        var queryable = dbContext.MarcacionesAsistencia
            .AsNoTracking()
            .Where(x => x.Activo);

        if (query.TerminalId.HasValue)
        {
            queryable = queryable.Where(x => x.TerminalId == query.TerminalId.Value);
        }

        var items = await queryable
            .OrderByDescending(x => x.FechaHoraUtc)
            .ThenByDescending(x => x.Id)
            .Take(limite)
            .Select(x => new MarcacionRecienteItem(
                x.Id,
                x.EmpleadoId,
                x.Empleado.NumeroDocumento,
                x.Empleado.Nombres + " " + x.Empleado.Apellidos,
                x.TipoMarcacion,
                x.MetodoIdentificacion,
                x.FechaHoraUtc,
                x.HoraEntradaComputadaUtc,
                x.FechaJornada,
                x.Notas,
                x.EsAlerta))
            .ToListAsync(ct);

        return Success(new Response(items));
    }
}
