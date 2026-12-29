using MinimalCqrs;

namespace SystemAcApi.Features.Productos.Update;

public sealed record ProductoInput(string Codigo, string Nombre, decimal Precio, long UnidadMedidaId, long CategoriaId);

public sealed record Command(long Id, ProductoInput Body) : ICommand<IHandlerResponse<Response>>;
