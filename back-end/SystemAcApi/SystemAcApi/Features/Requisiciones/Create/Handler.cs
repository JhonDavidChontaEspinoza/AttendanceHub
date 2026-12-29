using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Features.Requisiciones.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Requisiciones.Create;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        if (command.Tipo == TipoRequisicion.Especial && string.IsNullOrWhiteSpace(command.MotivoEspecial))
        {
            return Error("motivoEspecial es obligatorio para requisición especial.");
        }

        if (command.Tipo == TipoRequisicion.Ordinaria)
        {
            foreach (var comida in command.Comidas)
            {
                var existe = await dbContext.RequisicionesComida
                    .AnyAsync(x => x.OperacionId == command.OperacionId
                                   && x.FechaProduccion == command.FechaProduccion
                                   && x.TipoComidaId == comida.TipoComidaId
                                   && !x.Anulada, ct);
                if (existe)
                {
                    return Error("Ya existe una requisición ordinaria para operación, fecha y comida.");
                }
            }
        }

        var userName = currentUser?.UserName;
        var auditUser = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

        var entity = new Requisicion
        {
            Tipo = command.Tipo,
            OperacionId = command.OperacionId,
            FechaSolicitud = command.FechaSolicitud,
            FechaProduccion = command.FechaProduccion,
            Estado = EstadoRequisicion.Borrador,
            AlmacenId = command.AlmacenId,
            MotivoEspecial = command.MotivoEspecial,
            CreadoPor = auditUser
        };

        var detalles = await RequisicionRules.ConstruirDetallesAsync(command.Detalles, dbContext, ct);
        if (detalles.Error is not null)
        {
            return Error(detalles.Error);
        }

        foreach (var detalle in detalles.Items)
        {
            detalle.CreadoPor = auditUser;
        }
        entity.Detalles.AddRange(detalles.Items);

        if (command.Tipo == TipoRequisicion.Ordinaria)
        {
            foreach (var comida in command.Comidas)
            {
                var presupuesto = await RequisicionRules.ObtenerPresupuestoRacionAsync(dbContext, command.OperacionId, comida.TipoComidaId, command.FechaProduccion, ct);
                if (presupuesto is null)
                {
                    return Error($"No existe presupuesto para tipo comida {comida.TipoComidaId}.");
                }

                entity.Comidas.Add(new RequisicionComida
                {
                    TipoComidaId = comida.TipoComidaId,
                    Raciones = comida.Raciones,
                    PresupuestoRacion = presupuesto.Value,
                    OperacionId = command.OperacionId,
                    FechaProduccion = command.FechaProduccion,
                    Anulada = false,
                    CreadoPor = auditUser
                });
            }

            var costoValidation = RequisicionRules.ValidarCostosOrdinaria(entity);
            if (!costoValidation.EsValido)
            {
                return Error(costoValidation.Error!);
            }
        }

        dbContext.Requisiciones.Add(entity);
        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.Estado));
    }
}
