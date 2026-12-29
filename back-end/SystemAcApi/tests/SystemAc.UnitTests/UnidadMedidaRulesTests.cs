using SystemAcApi.Features.UnidadesMedida.Shared;
using Xunit;

namespace SystemAc.UnitTests;

public class UnidadMedidaRulesTests
{
    [Fact]
    public void Validate_accepts_valid_parameters()
    {
        UnidadMedidaRules.Validate("NIU", "UND", "Unidad");
    }

    [Theory]
    [InlineData("", "UND", "Unidad")]
    [InlineData(null, "UND", "Unidad")]
    [InlineData("   ", "UND", "Unidad")]
    public void Validate_rejects_empty_codigo_sunat(string? sunat, string comercial, string nombre)
    {
        Assert.Throws<ArgumentException>(() => UnidadMedidaRules.Validate(sunat!, comercial, nombre));
    }

    [Theory]
    [InlineData("NIU", "", "Unidad")]
    [InlineData("NIU", null, "Unidad")]
    [InlineData("NIU", "   ", "Unidad")]
    public void Validate_rejects_empty_codigo_comercial(string sunat, string? comercial, string nombre)
    {
        Assert.Throws<ArgumentException>(() => UnidadMedidaRules.Validate(sunat, comercial!, nombre));
    }

    [Theory]
    [InlineData("NIU", "UND", "")]
    [InlineData("NIU", "UND", null)]
    [InlineData("NIU", "UND", "   ")]
    public void Validate_rejects_empty_nombre(string sunat, string comercial, string? nombre)
    {
        Assert.Throws<ArgumentException>(() => UnidadMedidaRules.Validate(sunat, comercial, nombre!));
    }
}
