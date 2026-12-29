namespace SystemAcApi.Features.Operaciones.List;

public sealed record OperacionListItem(long Id, string Codigo, string Nombre, bool Activo);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<OperacionListItem> Items);
