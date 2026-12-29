using MinimalCqrs;

namespace SystemAcApi.Features.Operaciones.Delete;

public sealed record Command(long Id) : ICommand<IHandlerResponse<Response>>;
