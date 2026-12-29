namespace SystemAcApi.Features.Almacenes.List;

public sealed record AlmacenListItem(long Id, string Nombre, string CodigoSunat, bool Activo);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<AlmacenListItem> Items);
