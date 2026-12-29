using MinimalCqrs;
using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Asistencia.RegistrarPorCodigo;

public sealed record Command(
    string Codigo,
    TipoMarcacion TipoMarcacion,
    MetodoIdentificacion? MetodoIdentificacion = null,
    string? Notas = null,
    long? TerminalId = null) : ICommand<IHandlerResponse<Response>>;
