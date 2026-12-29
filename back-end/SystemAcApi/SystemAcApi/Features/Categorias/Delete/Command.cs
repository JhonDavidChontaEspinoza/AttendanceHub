using MinimalCqrs;

namespace SystemAcApi.Features.Categorias.Delete;

public sealed record Command(long Id) : ICommand<IHandlerResponse<Response>>;
