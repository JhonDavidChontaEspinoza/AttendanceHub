using MinimalCqrs;

namespace SystemAcApi.Features.Empleados.Delete;

public sealed record Command(long Id) : ICommand<IHandlerResponse<Response>>;
