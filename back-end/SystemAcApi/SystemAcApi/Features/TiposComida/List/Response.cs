namespace SystemAcApi.Features.TiposComida.List;

public sealed record TipoComidaItem(long Id, string Codigo, string Nombre);

public sealed record Response(IReadOnlyCollection<TipoComidaItem> Items);
