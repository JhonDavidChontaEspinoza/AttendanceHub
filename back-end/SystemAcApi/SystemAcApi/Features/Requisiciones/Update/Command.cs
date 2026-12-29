using MinimalCqrs;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Features.Requisiciones.Shared;

namespace SystemAcApi.Features.Requisiciones.Update;

public sealed record RequisicionUpdateInput(
    TipoRequisicion Tipo,
    long OperacionId,
    DateOnly FechaSolicitud,
    DateOnly FechaProduccion,
    long AlmacenId,
    string? MotivoEspecial,
    List<ComidaInput> Comidas,
    List<DetalleInput> Detalles);

public sealed record Command(long Id, RequisicionUpdateInput Body) : ICommand<IHandlerResponse<Response>>;
