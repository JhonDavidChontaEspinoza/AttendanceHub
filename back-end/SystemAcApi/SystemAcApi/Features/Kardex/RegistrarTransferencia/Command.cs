using MinimalCqrs;
using SystemAcApi.Features.Kardex.Shared;

namespace SystemAcApi.Features.Kardex.RegistrarTransferencia;

public sealed record Command(
    DateTime Fecha,
    long AlmacenOrigenId,
    long AlmacenDestinoId,
    string Documento,
    List<LineaTransferenciaInput> Lineas) : ICommand<IHandlerResponse<Response>>;
