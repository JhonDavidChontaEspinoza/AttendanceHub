using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Requisiciones.Despachar;

public sealed record Response(long Id, EstadoRequisicion Estado, long MovimientoId);
