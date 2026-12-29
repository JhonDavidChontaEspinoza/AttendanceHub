using MinimalCqrs;

namespace SystemAcApi.Features.Operaciones.Update;

public sealed record OperacionInput(string Codigo, string Nombre);

public sealed record Command(long Id, OperacionInput Body) : ICommand<IHandlerResponse<Response>>;
