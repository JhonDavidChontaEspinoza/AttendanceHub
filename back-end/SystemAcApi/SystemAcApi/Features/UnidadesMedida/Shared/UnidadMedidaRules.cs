namespace SystemAcApi.Features.UnidadesMedida.Shared;

public static class UnidadMedidaRules
{
    public static void Validate(string codigoSunat, string codigoComercial, string nombre)
    {
        if (string.IsNullOrWhiteSpace(codigoSunat))
            throw new ArgumentException("El código SUNAT de la unidad de medida es requerido.", nameof(codigoSunat));
        if (string.IsNullOrWhiteSpace(codigoComercial))
            throw new ArgumentException("El código comercial de la unidad de medida es requerido.", nameof(codigoComercial));
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la unidad de medida es requerido.", nameof(nombre));
    }
}
