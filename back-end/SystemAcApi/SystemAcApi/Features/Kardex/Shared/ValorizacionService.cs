namespace SystemAcApi.Features.Kardex.Shared;

public sealed record ResultadoValorizacion(decimal NuevoStock, decimal NuevoCostoPromedio, decimal CostoSalida);

public interface IValorizacionService
{
    ResultadoValorizacion RegistrarEntrada(decimal stockActual, decimal costoPromedioActual, decimal cantidadEntrada, decimal costoEntrada);
    ResultadoValorizacion RegistrarSalida(decimal stockActual, decimal costoPromedioActual, decimal cantidadSalida);
}

public class ValorizacionService : IValorizacionService
{
    public ResultadoValorizacion RegistrarEntrada(decimal stockActual, decimal costoPromedioActual, decimal cantidadEntrada, decimal costoEntrada)
    {
        if (cantidadEntrada <= 0)
        {
            throw new InvalidOperationException("La cantidad de entrada debe ser mayor a cero.");
        }

        var nuevoStock = stockActual + cantidadEntrada;
        var nuevoCosto = nuevoStock == 0
            ? 0
            : ((stockActual * costoPromedioActual) + (cantidadEntrada * costoEntrada)) / nuevoStock;

        return new ResultadoValorizacion(nuevoStock, decimal.Round(nuevoCosto, 6), 0);
    }

    public ResultadoValorizacion RegistrarSalida(decimal stockActual, decimal costoPromedioActual, decimal cantidadSalida)
    {
        if (cantidadSalida <= 0)
        {
            throw new InvalidOperationException("La cantidad de salida debe ser mayor a cero.");
        }

        if (cantidadSalida > stockActual)
        {
            throw new InvalidOperationException("La cantidad de salida supera el stock disponible.");
        }

        var costoSalida = decimal.Round(cantidadSalida * costoPromedioActual, 4);
        var nuevoStock = stockActual - cantidadSalida;

        return new ResultadoValorizacion(nuevoStock, costoPromedioActual, costoSalida);
    }
}
