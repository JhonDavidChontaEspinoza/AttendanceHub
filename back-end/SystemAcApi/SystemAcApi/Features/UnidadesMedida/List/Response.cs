namespace SystemAcApi.Features.UnidadesMedida.List;

public sealed record UnidadMedidaListItem(long Id, string CodigoSunat, string CodigoComercial, string Nombre, bool Activo);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<UnidadMedidaListItem> Items);
