global using PresupuestoRacion = SystemAcApi.Domain.Entities.PresupuestoRacion;

namespace SystemAcApi.Features.PresupuestosRacion.Shared;

public sealed record PresupuestoRacionModel(
    long Id,
    long OperacionId,
    string Operacion,
    long TipoComidaId,
    string TipoComida,
    decimal Monto,
    DateTime VigenteDesde,
    DateTime? VigenteHasta);
