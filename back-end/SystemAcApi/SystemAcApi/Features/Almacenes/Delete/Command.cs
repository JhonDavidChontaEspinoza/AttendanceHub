using MinimalCqrs;

namespace SystemAcApi.Features.Almacenes.Delete;

public sealed record Command(long Id) : ICommand<IHandlerResponse<Response>>;
