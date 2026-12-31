namespace SystemAcApi.Features.Consultas.ConsultarDni;

public sealed record Response(
    string Dni,
    string Nombres,
    string ApellidoPaterno,
    string ApellidoMaterno,
    string NombreCompleto,
    string? CodVerifica);
