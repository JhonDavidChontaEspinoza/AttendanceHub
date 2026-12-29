global using Requisicion = SystemAcApi.Domain.Entities.Requisicion;
global using RequisicionComida = SystemAcApi.Domain.Entities.RequisicionComida;
global using RequisicionDetalle = SystemAcApi.Domain.Entities.RequisicionDetalle;
global using Despacho = SystemAcApi.Domain.Entities.Despacho;

namespace SystemAcApi.Features.Requisiciones.Shared;

public sealed record RequisicionDto(
    long Id,
    Domain.Enums.TipoRequisicion Tipo,
    Domain.Enums.EstadoRequisicion Estado,
    DateOnly FechaSolicitud,
    DateOnly FechaProduccion,
    long OperacionId,
    string Operacion,
    long AlmacenId,
    string Almacen,
    string? MotivoEspecial,
    string? AprobadoPor,
    string? DespachadoPor);
