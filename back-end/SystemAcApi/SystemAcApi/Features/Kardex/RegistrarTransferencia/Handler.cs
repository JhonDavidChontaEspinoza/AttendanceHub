using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Features.Kardex.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Kardex.RegistrarTransferencia;

public sealed class Handler(AppDbContext dbContext, MovimientoInventarioService service, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        try
        {
            KardexRules.ValidarTransferencia(command.AlmacenOrigenId, command.AlmacenDestinoId, command.Documento, command.Lineas);

            var salida = await dbContext.TiposMovimiento.AsNoTracking().FirstOrDefaultAsync(x => x.Codigo == "TRANSFERENCIA_SALIDA", ct);
            var entrada = await dbContext.TiposMovimiento.AsNoTracking().FirstOrDefaultAsync(x => x.Codigo == "TRANSFERENCIA_ENTRADA", ct);
            if (salida is null || entrada is null)
            {
                return Error("No existen tipos de transferencia configurados.");
            }

            var userName = currentUser?.UserName;
            var auditUser = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

            await using var tx = await dbContext.Database.BeginTransactionAsync(ct);

            var lineasTransferencia = command.Lineas
                .Select(linea => new LineaMovimientoInput(linea.ProductoId, linea.Cantidad, null))
                .ToList();
            await service.ValidarStockDisponibleParaSalidaAsync(command.AlmacenOrigenId, lineasTransferencia, ct);

            var productoIds = command.Lineas.Select(x => x.ProductoId).Distinct().ToList();
            var costosPorProducto = await dbContext.SaldosProductoAlmacen.AsNoTracking()
                .Where(x => x.AlmacenId == command.AlmacenOrigenId && productoIds.Contains(x.ProductoId))
                .ToDictionaryAsync(x => x.ProductoId, x => x.CostoPromedio, ct);

            var lineasConCosto = command.Lineas
                .Select(linea => new LineaMovimientoInput(
                    linea.ProductoId,
                    linea.Cantidad,
                    costosPorProducto.GetValueOrDefault(linea.ProductoId, 0m)))
                .ToList();

            var docSalida = $"{command.Documento}-SAL";
            var docEntrada = $"{command.Documento}-ENT";

            await service.RegistrarMovimientoAsync(
                command.Fecha,
                salida.Id,
                command.AlmacenOrigenId,
                command.AlmacenOrigenId,
                docSalida,
                null,
                lineasConCosto,
                auditUser,
                ct);

            await service.RegistrarMovimientoAsync(
                command.Fecha,
                entrada.Id,
                command.AlmacenDestinoId,
                command.AlmacenDestinoId,
                docEntrada,
                null,
                lineasConCosto,
                auditUser,
                ct);

            await tx.CommitAsync(ct);

            return Success(new Response("Transferencia registrada."));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return Error(ex.Message);
        }
    }
}
