global using Producto = SystemAcApi.Domain.Entities.Producto;

namespace SystemAcApi.Features.Productos.Shared;

public sealed record ProductoModel(long Id, string Codigo, string Nombre, decimal Precio, long UnidadMedidaId, long CategoriaId, bool Activo);
