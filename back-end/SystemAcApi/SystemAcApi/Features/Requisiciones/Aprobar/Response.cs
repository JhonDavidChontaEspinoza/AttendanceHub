using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Requisiciones.Aprobar;

public sealed record Response(long Id, EstadoRequisicion Estado);
