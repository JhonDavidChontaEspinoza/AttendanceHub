using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Features.Requisiciones.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Requisiciones.Update;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var input = command.Body;
        var req = await dbContext.Requisiciones
            .Include(x => x.Comidas)
            .Include(x => x.Detalles)
            .FirstOrDefaultAsync(x => x.Id == command.Id, ct);

        if (req is null)
        {
            return Error("Requisición no encontrada.");
        }

        if (req.Estado != EstadoRequisicion.Borrador)
        {
            return Error("Solo requisiciones en BORRADOR pueden editarse.");
        }

        var userName = currentUser?.UserName;
        var auditUser = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

        req.OperacionId = input.OperacionId;
        req.FechaSolicitud = input.FechaSolicitud;
        req.FechaProduccion = input.FechaProduccion;
        req.AlmacenId = input.AlmacenId;
        req.MotivoEspecial = input.MotivoEspecial;
        req.Tipo = input.Tipo;
        req.ModificadoPor = auditUser;
        req.ModificadoEn = DateTime.UtcNow;

        var detalles = await RequisicionRules.ConstruirDetallesAsync(input.Detalles, dbContext, ct);
        if (detalles.Error is not null)
        {
            return Error(detalles.Error);
        }

        dbContext.RequisicionesComida.RemoveRange(req.Comidas);
        dbContext.RequisicionesDetalle.RemoveRange(req.Detalles);
        req.Comidas.Clear();
        req.Detalles.Clear();

        foreach (var detalle in detalles.Items)
        {
            detalle.CreadoPor = auditUser;
        }
        req.Detalles.AddRange(detalles.Items);

        if (input.Tipo == TipoRequisicion.Ordinaria)
        {
            foreach (var comida in input.Comidas)
            {
                var presupuesto = await RequisicionRules.ObtenerPresupuestoRacionAsync(dbContext, input.OperacionId, comida.TipoComidaId, input.FechaProduccion, ct);
                if (presupuesto is null)
                {
                    return Error($"No existe presupuesto para tipo comida {comida.TipoComidaId}.");
                }

                req.Comidas.Add(new RequisicionComida
                {
                    TipoComidaId = comida.TipoComidaId,
                    Raciones = comida.Raciones,
                    PresupuestoRacion = presupuesto.Value,
                    OperacionId = input.OperacionId,
                    FechaProduccion = input.FechaProduccion,
                    Anulada = false,
                    CreadoPor = auditUser
                });
            }

            var costoValidation = RequisicionRules.ValidarCostosOrdinaria(req);
            if (!costoValidation.EsValido)
            {
                return Error(costoValidation.Error!);
            }
        }

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(req.Id, req.Estado));
    }
}
