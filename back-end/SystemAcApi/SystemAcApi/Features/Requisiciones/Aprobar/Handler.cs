using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Requisiciones.Aprobar;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var req = await dbContext.Requisiciones.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (req is null)
        {
            return Error("Requisición no encontrada.");
        }

        if (req.Estado != EstadoRequisicion.Borrador)
        {
            return Error("Solo BORRADOR puede aprobarse.");
        }

        var userName = currentUser?.UserName;
        var auditUser = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

        req.Estado = EstadoRequisicion.Aprobada;
        req.AprobadoPor = auditUser;
        req.ModificadoPor = auditUser;
        req.ModificadoEn = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(req.Id, req.Estado));
    }
}
