using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Requisiciones.List;

public sealed record RequisicionListItem(
    long Id,
    TipoRequisicion Tipo,
    EstadoRequisicion Estado,
    DateOnly FechaSolicitud,
    DateOnly FechaProduccion,
    long OperacionId,
    string Operacion,
    string? AprobadoPor,
    string? DespachadoPor);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<RequisicionListItem> Items);
