using MinimalCqrs;

namespace SystemAcApi.Features.UnidadesMedida.Delete;

public sealed record Command(long Id) : ICommand<IHandlerResponse<Response>>;
