using Microsoft.EntityFrameworkCore;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.PresupuestosRacion.Shared;

public static class PresupuestoRacionRules
{
    private static readonly DateTime UtcDateTimeMaxValue = DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc);

    public static void Validate(long operacionId, long tipoComidaId, decimal monto, DateTime desde, DateTime? hasta)
    {
        if (operacionId <= 0)
            throw new ArgumentException("La operación es requerida.", nameof(operacionId));
        if (tipoComidaId <= 0)
            throw new ArgumentException("El tipo de comida es requerido.", nameof(tipoComidaId));
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser mayor a 0.", nameof(monto));
        if (hasta.HasValue && hasta.Value < desde)
            throw new ArgumentException("La fecha de fin debe ser mayor o igual a la fecha de inicio.", nameof(hasta));
    }

    public static DateTime NormalizeToUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => value,
        };

    public static DateTime? NormalizeToUtc(DateTime? value) =>
        value.HasValue ? NormalizeToUtc(value.Value) : null;

    public static async Task<bool> HaySolapePresupuestoAsync(
        long operacionId,
        long tipoComidaId,
        DateTime desde,
        DateTime? hasta,
        long? exclusionId,
        AppDbContext db,
        CancellationToken ct)
    {
        var query = db.PresupuestosRacion.AsNoTracking().Where(x =>
            x.OperacionId == operacionId &&
            x.TipoComidaId == tipoComidaId &&
            (!exclusionId.HasValue || x.Id != exclusionId.Value));

        return await query.AnyAsync(x =>
            x.VigenteDesde <= (hasta ?? UtcDateTimeMaxValue)
            && (x.VigenteHasta ?? UtcDateTimeMaxValue) >= desde, ct);
    }
}
