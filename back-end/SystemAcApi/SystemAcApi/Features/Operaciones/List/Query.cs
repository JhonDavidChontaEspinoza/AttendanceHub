using MinimalCqrs;

namespace SystemAcApi.Features.Operaciones.List;

public sealed record Query(int Page = 1, int PageSize = 25) : IQuery<IHandlerResponse<Response>>;
