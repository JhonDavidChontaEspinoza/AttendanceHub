namespace SystemAcApi.Features.Productos.Shared;

public static class ProductoRules
{
    public static void Validate(string codigo, string nombre, decimal precio, long unidadMedidaId, long categoriaId)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El código del producto es requerido.", nameof(codigo));
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del producto es requerido.", nameof(nombre));
        if (precio < 0)
            throw new ArgumentException("El precio no puede ser negativo.", nameof(precio));
        if (unidadMedidaId <= 0)
            throw new ArgumentException("La unidad de medida es requerida.", nameof(unidadMedidaId));
        if (categoriaId <= 0)
            throw new ArgumentException("La categoría es requerida.", nameof(categoriaId));
    }
}
