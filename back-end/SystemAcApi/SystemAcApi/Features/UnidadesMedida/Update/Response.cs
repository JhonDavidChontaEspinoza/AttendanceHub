namespace SystemAcApi.Features.UnidadesMedida.Update;

public sealed record Response(long Id, string CodigoSunat, string CodigoComercial, string Nombre, bool Activo);
