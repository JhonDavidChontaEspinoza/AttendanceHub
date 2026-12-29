namespace SystemAcApi.Features.Kardex.ConsultarValorizado;

public sealed record KardexValorizadoItem(
    DateTime Fecha,
    string Codigo,
    string Nombre,
    string Umd,
    string Movimiento,
    decimal Cantidad,
    decimal CostoUnitario,
    decimal CostoTotal,
    decimal CostoPromedioResultante);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<KardexValorizadoItem> Items);
