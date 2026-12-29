using MinimalCqrs;

namespace SystemAcApi.Features.Requisiciones.Aprobar;

public sealed record Command(long Id) : ICommand<IHandlerResponse<Response>>;
