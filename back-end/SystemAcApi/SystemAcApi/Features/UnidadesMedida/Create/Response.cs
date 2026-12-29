namespace SystemAcApi.Features.UnidadesMedida.Create;

public sealed record Response(long Id, string CodigoSunat, string CodigoComercial, string Nombre, bool Activo);
