using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Requisiciones.GetById;

public sealed record ComidaDetalleResponse(long TipoComidaId, string TipoComida, int Raciones, decimal PresupuestoRacion);

public sealed record LineaDetalleResponse(
    long ProductoId,
    string Codigo,
    string Producto,
    string Unidad,
    decimal CostoUnitario,
    decimal CantidadDesayuno,
    decimal CantidadAlmuerzo,
    decimal CantidadCena,
    decimal CantidadEspecial);

public sealed record Response(
    long Id,
    TipoRequisicion Tipo,
    EstadoRequisicion Estado,
    DateOnly FechaSolicitud,
    DateOnly FechaProduccion,
    long OperacionId,
    string Operacion,
    long AlmacenId,
    string Almacen,
    string? MotivoEspecial,
    string? AprobadoPor,
    string? DespachadoPor,
    IReadOnlyCollection<ComidaDetalleResponse> Comidas,
    IReadOnlyCollection<LineaDetalleResponse> Detalles);
