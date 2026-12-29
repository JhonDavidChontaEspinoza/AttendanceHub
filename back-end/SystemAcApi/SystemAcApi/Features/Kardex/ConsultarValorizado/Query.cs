using MinimalCqrs;

namespace SystemAcApi.Features.Kardex.ConsultarValorizado;

public sealed record Query(
    long? AlmacenId = null,
    long? ProductoId = null,
    DateTime? Desde = null,
    DateTime? Hasta = null,
    int Page = 1,
    int PageSize = 10) : IQuery<IHandlerResponse<Response>>;
