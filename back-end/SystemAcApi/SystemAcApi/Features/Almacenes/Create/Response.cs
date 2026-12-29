namespace SystemAcApi.Features.Almacenes.Create;

public sealed record Response(long Id, string Nombre, string CodigoSunat, bool Activo);
