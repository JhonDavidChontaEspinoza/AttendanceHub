namespace SystemAcApi.Features.Productos.Create;

public sealed record Response(long Id, string Codigo, string Nombre, decimal Precio, long UnidadMedidaId, long CategoriaId, bool Activo);
