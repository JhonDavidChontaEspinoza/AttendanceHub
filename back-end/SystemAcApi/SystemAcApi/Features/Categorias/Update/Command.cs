using MinimalCqrs;

namespace SystemAcApi.Features.Categorias.Update;

public sealed record CategoriaInput(string Nombre, string? Descripcion);

public sealed record Command(long Id, CategoriaInput Body) : ICommand<IHandlerResponse<Response>>;
