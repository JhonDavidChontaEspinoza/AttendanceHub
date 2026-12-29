namespace SystemAcApi.Features.TiposMovimiento.List;

public sealed record TipoMovimientoItem(long Id, string Codigo, string Nombre, string Naturaleza);

public sealed record Response(IReadOnlyCollection<TipoMovimientoItem> Items);
