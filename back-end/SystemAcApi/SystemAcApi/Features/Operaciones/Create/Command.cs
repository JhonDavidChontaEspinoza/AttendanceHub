using MinimalCqrs;

namespace SystemAcApi.Features.Operaciones.Create;

public sealed record Command(string Codigo, string Nombre) : ICommand<IHandlerResponse<Response>>;
