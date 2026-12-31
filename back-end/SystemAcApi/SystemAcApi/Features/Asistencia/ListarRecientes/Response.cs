using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Asistencia.ListarRecientes;

public sealed record MarcacionRecienteItem(
    long Id,
    long EmpleadoId,
    string NumeroDocumento,
    string NombreCompleto,
    TipoMarcacion TipoMarcacion,
    MetodoIdentificacion MetodoIdentificacion,
    DateTime FechaHoraUtc,
    DateTime? HoraEntradaComputadaUtc,
    DateOnly FechaJornada,
    string? Notas,
    bool EsAlerta);

public sealed record Response(IReadOnlyCollection<MarcacionRecienteItem> Items);
