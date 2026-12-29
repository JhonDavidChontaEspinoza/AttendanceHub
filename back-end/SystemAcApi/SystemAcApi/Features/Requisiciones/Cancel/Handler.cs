using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Requisiciones.Cancel;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var req = await dbContext.Requisiciones
            .Include(x => x.Comidas)
            .FirstOrDefaultAsync(x => x.Id == command.Id, ct);

        if (req is null)
        {
            return Error("Requisición no encontrada.");
        }

        if (req.Estado == EstadoRequisicion.Despachada)
        {
            return Error("Una requisición despachada no puede anularse.");
        }

        if (req.Estado is not (EstadoRequisicion.Borrador or EstadoRequisicion.Aprobada))
        {
            return Error("Solo BORRADOR o APROBADA pueden anularse.");
        }

        var userName = currentUser?.UserName;
        var auditUser = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

        req.Estado = EstadoRequisicion.Anulada;
        req.ModificadoPor = auditUser;
        req.ModificadoEn = DateTime.UtcNow;

        foreach (var comida in req.Comidas)
        {
            comida.Anulada = true;
            comida.ModificadoPor = auditUser;
            comida.ModificadoEn = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(req.Id, req.Estado));
    }
}
