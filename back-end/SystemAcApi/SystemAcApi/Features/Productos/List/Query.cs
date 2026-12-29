using MinimalCqrs;

namespace SystemAcApi.Features.Productos.List;

public sealed record Query(int Page = 1, int PageSize = 25, string? Search = null) : IQuery<IHandlerResponse<Response>>;
