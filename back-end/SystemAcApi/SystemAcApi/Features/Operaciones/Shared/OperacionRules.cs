namespace SystemAcApi.Features.Operaciones.Shared;

public static class OperacionRules
{
    public static void Validate(string codigo, string nombre)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El código de la operación es requerido.", nameof(codigo));
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la operación es requerido.", nameof(nombre));
    }
}
