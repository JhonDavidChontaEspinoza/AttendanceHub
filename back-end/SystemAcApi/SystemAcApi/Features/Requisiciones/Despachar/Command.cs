using MinimalCqrs;

namespace SystemAcApi.Features.Requisiciones.Despachar;

public sealed record Command(long Id) : ICommand<IHandlerResponse<Response>>;
