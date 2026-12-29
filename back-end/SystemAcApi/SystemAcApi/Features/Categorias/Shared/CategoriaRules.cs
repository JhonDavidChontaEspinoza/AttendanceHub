namespace SystemAcApi.Features.Categorias.Shared;

public static class CategoriaRules
{
    public static void Validate(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la categoría es requerido.", nameof(nombre));
    }
}
