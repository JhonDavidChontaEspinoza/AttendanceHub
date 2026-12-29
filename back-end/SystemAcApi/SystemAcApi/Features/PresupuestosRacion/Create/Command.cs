using MinimalCqrs;

namespace SystemAcApi.Features.PresupuestosRacion.Create;

public sealed record Command(long OperacionId, long TipoComidaId, decimal Monto, DateTime VigenteDesde, DateTime? VigenteHasta) : ICommand<IHandlerResponse<Response>>;
