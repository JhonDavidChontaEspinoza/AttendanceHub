using MinimalCqrs;

namespace SystemAcApi.Features.PresupuestosRacion.Update;

public sealed record PresupuestoInput(long OperacionId, long TipoComidaId, decimal Monto, DateTime VigenteDesde, DateTime? VigenteHasta);

public sealed record Command(long Id, PresupuestoInput Body) : ICommand<IHandlerResponse<Response>>;
