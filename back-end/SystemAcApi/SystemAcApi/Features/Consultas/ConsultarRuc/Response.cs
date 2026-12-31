namespace SystemAcApi.Features.Consultas.ConsultarRuc;

public sealed record Response(
    string Ruc,
    string RazonSocial,
    string? NombreComercial,
    string? Estado,
    string? Condicion,
    string? Direccion,
    string? Departamento,
    string? Provincia,
    string? Distrito,
    string? Ubigeo);
