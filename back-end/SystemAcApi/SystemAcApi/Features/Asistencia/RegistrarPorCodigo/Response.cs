using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Asistencia.RegistrarPorCodigo;

public sealed record Response(
    long Id,
    long EmpleadoId,
    string NumeroDocumento,
    string NombreCompleto,
    string? Cargo,
    TipoMarcacion TipoMarcacion,
    MetodoIdentificacion MetodoIdentificacion,
    DateTime FechaHoraUtc,
    DateTime? HoraEntradaComputadaUtc,
    DateOnly FechaJornada,
    string? Notas,
    bool EsAlerta);
