using MinimalCqrs;

namespace SystemAcApi.Features.Productos.Delete;

public sealed record Command(long Id) : ICommand<IHandlerResponse<Response>>;
