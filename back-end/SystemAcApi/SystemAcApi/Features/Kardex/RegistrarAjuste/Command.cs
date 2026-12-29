using MinimalCqrs;
using SystemAcApi.Features.Kardex.Shared;

namespace SystemAcApi.Features.Kardex.RegistrarAjuste;

public sealed record Command(
    DateTime Fecha,
    long AlmacenId,
    bool EsEntrada,
    string Documento,
    List<LineaEntradaInput> Lineas) : ICommand<IHandlerResponse<Response>>;
