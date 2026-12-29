namespace SystemAcApi.Features.Kardex.ConsultarFisico;

public sealed record KardexFisicoItem(
    DateTime Fecha,
    string Codigo,
    string Producto,
    decimal? Entrada,
    decimal? Salida,
    decimal Saldo,
    string? Descripcion,
    string? NombreYApellido,
    string? Cargo,
    string? Firma,
    string? Observacion);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<KardexFisicoItem> Items);
