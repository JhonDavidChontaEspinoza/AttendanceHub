using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Kardex.CerrarPeriodo;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        if (command.Mes is < 1 or > 12)
        {
            return Error("Mes inválido.");
        }

        var existente = await dbContext.CierresPeriodo.FirstOrDefaultAsync(x => x.Anio == command.Anio && x.Mes == command.Mes, ct);
        if (existente is not null && existente.Estado == EstadoCierrePeriodo.Cerrado)
        {
            return Error("El periodo ya está cerrado.");
        }

        var userName = currentUser?.UserName;
        var auditUser = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

        var cierre = existente ?? new CierrePeriodo { Anio = command.Anio, Mes = command.Mes, CreadoPor = auditUser };
        cierre.Estado = EstadoCierrePeriodo.Cerrado;
        cierre.CerradoEn = DateTime.UtcNow;
        cierre.CerradoPor = auditUser;
        cierre.ModificadoPor = auditUser;
        cierre.ModificadoEn = DateTime.UtcNow;

        if (existente is null)
        {
            dbContext.CierresPeriodo.Add(cierre);
            await dbContext.SaveChangesAsync(ct);
        }

        var saldos = await dbContext.SaldosProductoAlmacen.AsNoTracking().ToListAsync(ct);
        var snapshot = saldos.Select(x => new CierrePeriodoSaldo
        {
            CierreId = cierre.Id,
            ProductoId = x.ProductoId,
            AlmacenId = x.AlmacenId,
            StockInicial = x.Stock,
            ValorInicial = decimal.Round(x.Stock * x.CostoPromedio, 4),
            StockFinal = x.Stock,
            ValorFinal = decimal.Round(x.Stock * x.CostoPromedio, 4),
            CreadoPor = auditUser
        });

        dbContext.CierresPeriodoSaldo.RemoveRange(dbContext.CierresPeriodoSaldo.Where(x => x.CierreId == cierre.Id));
        await dbContext.CierresPeriodoSaldo.AddRangeAsync(snapshot, ct);
        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(cierre.Id, cierre.Anio, cierre.Mes, cierre.Estado));
    }
}
