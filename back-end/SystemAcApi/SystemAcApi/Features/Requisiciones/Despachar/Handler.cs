using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Features.Kardex.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Requisiciones.Despachar;

public sealed class Handler(AppDbContext dbContext, MovimientoInventarioService inventarioService, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var req = await dbContext.Requisiciones
            .Include(x => x.Detalles)
            .FirstOrDefaultAsync(x => x.Id == command.Id, ct);

        if (req is null)
        {
            return Error("Requisición no encontrada.");
        }

        if (req.Estado != EstadoRequisicion.Aprobada)
        {
            return Error("Solo requisiciones APROBADAS pueden despacharse.");
        }

        if (await dbContext.Despachos.AnyAsync(x => x.RequisicionId == command.Id, ct))
        {
            return Error("La requisición ya fue despachada.");
        }

        var tipo = await dbContext.TiposMovimiento.AsNoTracking().FirstOrDefaultAsync(x => x.Codigo == "CONSUMO_REQUISICION", ct);
        if (tipo is null)
        {
            return Error("No existe tipo movimiento CONSUMO_REQUISICION.");
        }

        var userName = currentUser?.UserName;
        var auditUser = !string.IsNullOrWhiteSpace(userName) ? userName : "system";
        var userId = currentUser?.UserId ?? 1;

        var lineas = req.Detalles.Select(x => new LineaMovimientoInput(
            x.ProductoId,
            req.Tipo == TipoRequisicion.Especial ? x.CantidadEspecial : (x.CantidadDesayuno + x.CantidadAlmuerzo + x.CantidadCena),
            null)).ToList();

        await using var tx = await dbContext.Database.BeginTransactionAsync(ct);
        MovimientoCabecera movimiento;
        try
        {
            movimiento = await inventarioService.RegistrarMovimientoAsync(
                DateTime.UtcNow,
                tipo.Id,
                req.AlmacenId,
                req.AlmacenId,
                $"REQ-{req.Id}",
                req.Id,
                lineas,
                auditUser,
                ct);
        }
        catch (InvalidOperationException ex)
        {
            return Error(ex.Message);
        }

        dbContext.Despachos.Add(new Despacho
        {
            RequisicionId = req.Id,
            Fecha = DateTime.UtcNow,
            UsuarioId = userId,
            MovimientoId = movimiento.Id,
            CreadoPor = auditUser
        });

        req.Estado = EstadoRequisicion.Despachada;
        req.DespachadoPor = auditUser;
        req.ModificadoPor = auditUser;
        req.ModificadoEn = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return Success(new Response(req.Id, req.Estado, movimiento.Id));
    }
}
