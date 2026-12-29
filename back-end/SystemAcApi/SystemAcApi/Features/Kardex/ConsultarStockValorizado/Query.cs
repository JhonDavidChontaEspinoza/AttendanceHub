using MinimalCqrs;

namespace SystemAcApi.Features.Kardex.ConsultarStockValorizado;

public sealed record Query(
    long? AlmacenId = null,
    string? Search = null) : IQuery<IHandlerResponse<Response>>;
