namespace SystemAcApi.Features.Productos.List;

public sealed record ProductoListItem(
    long Id,
    string Codigo,
    string Nombre,
    decimal Precio,
    long UnidadMedidaId,
    string UnidadMedida,
    long CategoriaId,
    string Categoria,
    bool Activo);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<ProductoListItem> Items);
