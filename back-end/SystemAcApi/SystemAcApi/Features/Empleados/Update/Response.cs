using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Empleados.Update;

public sealed record Response(
    long Id,
    TipoDocumentoIdentidad TipoDocumento,
    string NumeroDocumento,
    string? CodigoRfid,
    string Nombres,
    string Apellidos,
    string NombreCompleto,
    string? Cargo,
    long? OperacionId,
    bool Activo);
