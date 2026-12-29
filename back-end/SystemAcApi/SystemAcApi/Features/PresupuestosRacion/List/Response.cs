namespace SystemAcApi.Features.PresupuestosRacion.List;

public sealed record PresupuestoListItem(
    long Id,
    long OperacionId,
    string Operacion,
    long TipoComidaId,
    string TipoComida,
    decimal Monto,
    DateTime VigenteDesde,
    DateTime? VigenteHasta);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<PresupuestoListItem> Items);
