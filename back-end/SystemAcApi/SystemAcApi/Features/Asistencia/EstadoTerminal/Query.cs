using MinimalCqrs;

namespace SystemAcApi.Features.Asistencia.EstadoTerminal;

public sealed record Query(long? TerminalId = null) : IQuery<IHandlerResponse<Response>>;
