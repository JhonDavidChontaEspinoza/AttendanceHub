using MinimalCqrs;

namespace SystemAcApi.Features.Requisiciones.Cancel;

public sealed record Command(long Id) : ICommand<IHandlerResponse<Response>>;
