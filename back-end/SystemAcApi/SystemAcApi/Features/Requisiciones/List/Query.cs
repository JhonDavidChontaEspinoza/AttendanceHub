using MinimalCqrs;
using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Requisiciones.List;

public sealed record Query(
    EstadoRequisicion? Estado = null,
    TipoRequisicion? Tipo = null,
    int Page = 1,
    int PageSize = 25) : IQuery<IHandlerResponse<Response>>;
