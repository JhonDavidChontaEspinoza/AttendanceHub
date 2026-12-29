using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Requisiciones.Update;

public sealed record Response(long Id, EstadoRequisicion Estado);
