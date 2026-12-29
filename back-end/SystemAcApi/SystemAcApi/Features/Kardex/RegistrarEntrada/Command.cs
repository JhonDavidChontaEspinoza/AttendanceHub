using MinimalCqrs;
using SystemAcApi.Features.Kardex.Shared;

namespace SystemAcApi.Features.Kardex.RegistrarEntrada;

public sealed record Command(
    DateTime Fecha,
    long AlmacenId,
    string Documento,
    List<LineaEntradaInput> Lineas) : ICommand<IHandlerResponse<Response>>;
