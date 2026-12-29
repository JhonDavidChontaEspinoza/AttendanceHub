using System.Globalization;

namespace SystemAcApi.Features.Kardex.Shared;

public sealed record FaltanteStockItem(
    string ProductoNombre,
    string? UnidadMedida,
    decimal Disponible,
    decimal Solicitado);

public static class KardexRules
{
    public static void ValidarLineaEntrada(long productoId, decimal cantidad, decimal costoUnitario)
    {
        if (productoId <= 0)
            throw new ArgumentException("El producto es requerido.", nameof(productoId));
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a 0.", nameof(cantidad));
        if (costoUnitario < 0)
            throw new ArgumentException("El costo unitario no puede ser negativo.", nameof(costoUnitario));
    }

    public static void ValidarEntrada(long almacenId, string documento, IReadOnlyCollection<LineaEntradaInput> lineas)
    {
        if (almacenId <= 0)
            throw new ArgumentException("El almacén es requerido.", nameof(almacenId));
        if (string.IsNullOrWhiteSpace(documento))
            throw new ArgumentException("El documento es requerido.", nameof(documento));
        if (lineas == null || lineas.Count == 0)
            throw new ArgumentException("Debe ingresar al menos una línea.", nameof(lineas));

        foreach (var linea in lineas)
        {
            ValidarLineaEntrada(linea.ProductoId, linea.Cantidad, linea.CostoUnitario);
        }
    }

    public static void ValidarTransferencia(long almacenOrigenId, long almacenDestinoId, string documento, IReadOnlyCollection<LineaTransferenciaInput> lineas)
    {
        if (almacenOrigenId <= 0)
            throw new ArgumentException("El almacén de origen es requerido.", nameof(almacenOrigenId));
        if (almacenDestinoId <= 0)
            throw new ArgumentException("El almacén de destino es requerido.", nameof(almacenDestinoId));
        if (almacenOrigenId == almacenDestinoId)
            throw new ArgumentException("El almacén origen y destino deben ser distintos.");
        if (string.IsNullOrWhiteSpace(documento))
            throw new ArgumentException("El documento es requerido.", nameof(documento));
        if (lineas == null || lineas.Count == 0)
            throw new ArgumentException("Debe ingresar al menos una línea.", nameof(lineas));

        foreach (var linea in lineas)
        {
            if (linea.ProductoId <= 0)
                throw new ArgumentException("El producto es requerido.", nameof(linea.ProductoId));
            if (linea.Cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a 0.", nameof(linea.Cantidad));
        }
    }

    public static string MensajeStockInsuficiente(
        string productoNombre,
        string? unidadMedida,
        decimal disponible,
        decimal solicitado)
    {
        return MensajeStockInsuficiente([new FaltanteStockItem(productoNombre, unidadMedida, disponible, solicitado)]);
    }

    public static string MensajeStockInsuficiente(IReadOnlyCollection<FaltanteStockItem> faltantes)
    {
        if (faltantes.Count == 1)
        {
            var unico = faltantes.First();
            var nombre = string.IsNullOrWhiteSpace(unico.ProductoNombre) ? "producto" : unico.ProductoNombre.Trim();
            var udm = string.IsNullOrWhiteSpace(unico.UnidadMedida) ? string.Empty : $" {unico.UnidadMedida.Trim().ToLowerInvariant()}";
            var disp = unico.Disponible.ToString("0.00", CultureInfo.InvariantCulture);
            var sol = unico.Solicitado.ToString("0.00", CultureInfo.InvariantCulture);
            return $"Stock insuficiente para {nombre}. Disponible: {disp}{udm}, solicitado: {sol}{udm}.";
        }

        var lineas = faltantes.Select(item =>
        {
            var nombre = string.IsNullOrWhiteSpace(item.ProductoNombre) ? "producto" : item.ProductoNombre.Trim();
            var udm = string.IsNullOrWhiteSpace(item.UnidadMedida) ? string.Empty : $" {item.UnidadMedida.Trim().ToLowerInvariant()}";
            var disp = item.Disponible.ToString("0.00", CultureInfo.InvariantCulture);
            var sol = item.Solicitado.ToString("0.00", CultureInfo.InvariantCulture);
            return $"• {nombre} (Disponible: {disp}{udm}, solicitado: {sol}{udm})";
        });

        return $"Stock insuficiente para:\n{string.Join("\n", lineas)}";
    }
}
