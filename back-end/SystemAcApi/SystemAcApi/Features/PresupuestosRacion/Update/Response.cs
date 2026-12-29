namespace SystemAcApi.Features.PresupuestosRacion.Update;

public sealed record Response(long Id, long OperacionId, long TipoComidaId, decimal Monto, DateTime VigenteDesde, DateTime? VigenteHasta);
