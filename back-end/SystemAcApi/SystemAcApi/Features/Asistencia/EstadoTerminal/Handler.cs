using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Asistencia.EstadoTerminal;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var terminal = query.TerminalId.HasValue
            ? await dbContext.TerminalesMarcacion.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == query.TerminalId.Value && x.Activo, ct)
            : await dbContext.TerminalesMarcacion.AsNoTracking()
                .Where(x => x.Activo)
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync(ct);

        if (terminal is null)
        {
            return Success(new Response(
                null,
                "TERM-001",
                "Terminal Principal",
                "Sede Principal · Lima, PE",
                DateTime.UtcNow,
                true));
        }

        return Success(new Response(
            terminal.Id,
            terminal.Codigo,
            terminal.Nombre,
            terminal.Ubicacion,
            DateTime.UtcNow,
            true));
    }
}
