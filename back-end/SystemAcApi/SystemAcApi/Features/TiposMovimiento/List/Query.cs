using MinimalCqrs;

namespace SystemAcApi.Features.TiposMovimiento.List;

public sealed record Query : IQuery<IHandlerResponse<Response>>;
