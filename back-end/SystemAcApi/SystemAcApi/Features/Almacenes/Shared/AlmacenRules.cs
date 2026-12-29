global using Almacen = SystemAcApi.Domain.Entities.Almacen;

namespace SystemAcApi.Features.Almacenes.Shared;

public static class AlmacenRules
{
    public static void Validate(string nombre, string codigoSunat)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del almacén es requerido.", nameof(nombre));
        if (string.IsNullOrWhiteSpace(codigoSunat))
            throw new ArgumentException("El código SUNAT es requerido.", nameof(codigoSunat));
    }
}
