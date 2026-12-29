using MinimalCqrs;

namespace SystemAcApi.Features.Requisiciones.GetById;

public sealed record Query(long Id) : IQuery<IHandlerResponse<Response>>;
