using MinimalCqrs;

namespace SystemAcApi.Features.Asistencia.ListarRecientes;

public sealed record Query(long? TerminalId = null, int Limite = 20) : IQuery<IHandlerResponse<Response>>;
