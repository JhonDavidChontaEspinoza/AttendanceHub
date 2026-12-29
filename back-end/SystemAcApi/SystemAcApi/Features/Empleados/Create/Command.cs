using MinimalCqrs;
using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Empleados.Create;

public sealed record Command(
    TipoDocumentoIdentidad TipoDocumento,
    string NumeroDocumento,
    string? CodigoRfid,
    string Nombres,
    string Apellidos,
    string? Cargo,
    long? OperacionId) : ICommand<IHandlerResponse<Response>>;
