using MinimalCqrs;

namespace SystemAcApi.Features.Categorias.List;

public sealed record Query(int Page = 1, int PageSize = 25) : IQuery<IHandlerResponse<Response>>;
