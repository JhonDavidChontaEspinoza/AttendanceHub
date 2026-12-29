using MinimalCqrs;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Features.Requisiciones.Shared;

namespace SystemAcApi.Features.Requisiciones.Create;

public sealed record Command(
    TipoRequisicion Tipo,
    long OperacionId,
    DateOnly FechaSolicitud,
    DateOnly FechaProduccion,
    long AlmacenId,
    string? MotivoEspecial,
    List<ComidaInput> Comidas,
    List<DetalleInput> Detalles) : ICommand<IHandlerResponse<Response>>;
