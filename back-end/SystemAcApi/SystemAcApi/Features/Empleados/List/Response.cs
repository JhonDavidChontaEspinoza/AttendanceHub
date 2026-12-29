using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Empleados.List;

public sealed record EmpleadoListItem(
    long Id,
    TipoDocumentoIdentidad TipoDocumento,
    string NumeroDocumento,
    string? CodigoRfid,
    string Nombres,
    string Apellidos,
    string NombreCompleto,
    string? Cargo,
    long? OperacionId,
    string? OperacionNombre,
    bool Activo);

public sealed record Response(int Page, int PageSize, int Total, IReadOnlyCollection<EmpleadoListItem> Items);
