namespace SystemAcApi.Features.Asistencia.EstadoTerminal;

public sealed record Response(
    long? TerminalId,
    string Codigo,
    string Nombre,
    string Ubicacion,
    DateTime ServidorUtc,
    bool EnLinea);
