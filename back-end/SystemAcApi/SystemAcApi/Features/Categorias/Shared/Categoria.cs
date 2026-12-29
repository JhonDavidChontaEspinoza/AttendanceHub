global using Categoria = SystemAcApi.Domain.Entities.Categoria;

namespace SystemAcApi.Features.Categorias.Shared;

public sealed record CategoriaModel(long Id, string Nombre, string? Descripcion, bool Activo);
