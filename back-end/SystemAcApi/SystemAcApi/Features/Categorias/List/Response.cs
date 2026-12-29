namespace SystemAcApi.Features.Categorias.List;

public sealed record CategoriaListItem(long Id, string Nombre, string? Descripcion, bool Activo);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<CategoriaListItem> Items);
