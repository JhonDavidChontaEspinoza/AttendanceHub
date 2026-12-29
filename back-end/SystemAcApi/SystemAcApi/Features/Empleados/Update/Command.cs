using MinimalCqrs;
using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Empleados.Update;

public sealed record EmpleadoInput(
    TipoDocumentoIdentidad TipoDocumento,
    string NumeroDocumento,
    string? CodigoRfid,
    string Nombres,
    string Apellidos,
    string? Cargo,
    long? OperacionId);

public sealed record Command(long Id, EmpleadoInput Body) : ICommand<IHandlerResponse<Response>>;
