using MinimalCqrs;

namespace SystemAcApi.Features.Productos.Create;

public sealed record Command(string Codigo, string Nombre, decimal Precio, long UnidadMedidaId, long CategoriaId) : ICommand<IHandlerResponse<Response>>;
