using MinimalCqrs;

namespace SystemAcApi.Features.TiposComida.List;

public sealed record Query : IQuery<IHandlerResponse<Response>>;
