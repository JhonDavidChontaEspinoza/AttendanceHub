using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Features.Kardex.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Kardex.RegistrarAjuste;

public sealed class Handler(AppDbContext dbContext, MovimientoInventarioService service, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        try
        {
            KardexRules.ValidarEntrada(command.AlmacenId, command.Documento, command.Lineas);

            var codigo = command.EsEntrada ? "AJUSTE_ENTRADA" : "AJUSTE_SALIDA";
            var tipo = await dbContext.TiposMovimiento.AsNoTracking().FirstOrDefaultAsync(x => x.Codigo == codigo, ct);
            if (tipo is null)
            {
                return Error($"No existe tipo movimiento {codigo}.");
            }

            var userName = currentUser?.UserName;
            var auditUser = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

            await using var tx = await dbContext.Database.BeginTransactionAsync(ct);
            var movimiento = await service.RegistrarMovimientoAsync(
                command.Fecha,
                tipo.Id,
                command.AlmacenId,
                command.AlmacenId,
                command.Documento,
                null,
                command.Lineas.Select(x => new LineaMovimientoInput(x.ProductoId, x.Cantidad, x.CostoUnitario)).ToList(),
                auditUser,
                ct);
            await tx.CommitAsync(ct);

            return Success(new Response(movimiento.Id));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return Error(ex.Message);
        }
    }
}
