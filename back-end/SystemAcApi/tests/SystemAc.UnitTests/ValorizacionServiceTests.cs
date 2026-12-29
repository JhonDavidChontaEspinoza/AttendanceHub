using SystemAcApi.Application.Kardex;

namespace SystemAc.UnitTests;

public class ValorizacionServiceTests
{
    private readonly ValorizacionService _service = new();

    [Fact]
    public void RegistrarEntrada_DebeCalcularPromedioPonderado()
    {
        var result = _service.RegistrarEntrada(stockActual: 2m, costoPromedioActual: 9m, cantidadEntrada: 10m, costoEntrada: 12m);

        Assert.Equal(12m, result.NuevoStock);
        Assert.Equal(11.5m, result.NuevoCostoPromedio);
    }

    [Fact]
    public void RegistrarSalida_DebeConservarCostoPromedio()
    {
        var result = _service.RegistrarSalida(stockActual: 20m, costoPromedioActual: 9m, cantidadSalida: 18m);

        Assert.Equal(2m, result.NuevoStock);
        Assert.Equal(9m, result.NuevoCostoPromedio);
        Assert.Equal(162m, result.CostoSalida);
    }

    [Fact]
    public void RegistrarSalida_DebeFallarCuandoNoHayStock()
    {
        Assert.Throws<InvalidOperationException>(() => _service.RegistrarSalida(5m, 3m, 8m));
    }
}
