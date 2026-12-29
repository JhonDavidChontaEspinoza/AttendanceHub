namespace SystemAcApi.Features.Almacenes.Update;

public sealed record Response(long Id, string Nombre, string CodigoSunat, bool Activo);
