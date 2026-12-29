using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Requisiciones.Create;

public sealed record Response(long Id, EstadoRequisicion Estado);
