using MinimalCqrs;

namespace SystemAcApi.Features.Categorias.Create;

public sealed record Command(string Nombre, string? Descripcion) : ICommand<IHandlerResponse<Response>>;
