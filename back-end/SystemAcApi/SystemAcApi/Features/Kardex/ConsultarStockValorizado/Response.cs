namespace SystemAcApi.Features.Kardex.ConsultarStockValorizado;

public sealed record StockValorizadoItem(
    long ProductoId,
    string Codigo,
    string Descripcion,
    string Udm,
    decimal StockFisico,
    decimal CostoUnitario,
    decimal TotalCostoValorizado,
    long AlmacenId,
    string AlmacenNombre);

public sealed record Response(
    decimal TotalValorizadoGlobal,
    decimal TotalStockGlobal,
    int TotalProductos,
    IReadOnlyCollection<StockValorizadoItem> Items);
