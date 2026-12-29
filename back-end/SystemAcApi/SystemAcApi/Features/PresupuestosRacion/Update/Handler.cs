using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Features.PresupuestosRacion.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.PresupuestosRacion.Update;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var input = command.Body;
        PresupuestoRacionRules.Validate(input.OperacionId, input.TipoComidaId, input.Monto, input.VigenteDesde, input.VigenteHasta);

        var desdeUtc = PresupuestoRacionRules.NormalizeToUtc(input.VigenteDesde);
        var hastaUtc = PresupuestoRacionRules.NormalizeToUtc(input.VigenteHasta);

        var entity = await dbContext.PresupuestosRacion.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (entity is null)
        {
            return Error("Presupuesto no encontrado.");
        }

        if (await PresupuestoRacionRules.HaySolapePresupuestoAsync(input.OperacionId, input.TipoComidaId, desdeUtc, hastaUtc, command.Id, dbContext, ct))
        {
            return Error("El rango de vigencia se solapa con otro presupuesto.");
        }

        var userName = currentUser?.UserName;

        entity.OperacionId = input.OperacionId;
        entity.TipoComidaId = input.TipoComidaId;
        entity.Monto = input.Monto;
        entity.VigenteDesde = desdeUtc;
        entity.VigenteHasta = hastaUtc;
        entity.ModificadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system";
        entity.ModificadoEn = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.OperacionId, entity.TipoComidaId, entity.Monto, entity.VigenteDesde, entity.VigenteHasta));
    }
}
