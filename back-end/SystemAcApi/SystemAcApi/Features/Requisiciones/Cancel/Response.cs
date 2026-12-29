using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Requisiciones.Cancel;

public sealed record Response(long Id, EstadoRequisicion Estado);
