using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Features.PresupuestosRacion.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.PresupuestosRacion.Create;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        PresupuestoRacionRules.Validate(command.OperacionId, command.TipoComidaId, command.Monto, command.VigenteDesde, command.VigenteHasta);

        var desdeUtc = PresupuestoRacionRules.NormalizeToUtc(command.VigenteDesde);
        var hastaUtc = PresupuestoRacionRules.NormalizeToUtc(command.VigenteHasta);

        if (await PresupuestoRacionRules.HaySolapePresupuestoAsync(command.OperacionId, command.TipoComidaId, desdeUtc, hastaUtc, null, dbContext, ct))
        {
            return Error("El rango de vigencia se solapa con otro presupuesto.");
        }

        var userName = currentUser?.UserName;

        var entity = new PresupuestoRacion
        {
            OperacionId = command.OperacionId,
            TipoComidaId = command.TipoComidaId,
            Monto = command.Monto,
            VigenteDesde = desdeUtc,
            VigenteHasta = hastaUtc,
            CreadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system"
        };

        dbContext.PresupuestosRacion.Add(entity);
        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.OperacionId, entity.TipoComidaId, entity.Monto, entity.VigenteDesde, entity.VigenteHasta));
    }
}
