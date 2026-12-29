using MinimalCqrs;

namespace SystemAcApi.Features.Almacenes.Create;

public sealed record Command(string Nombre, string CodigoSunat) : ICommand<IHandlerResponse<Response>>;
