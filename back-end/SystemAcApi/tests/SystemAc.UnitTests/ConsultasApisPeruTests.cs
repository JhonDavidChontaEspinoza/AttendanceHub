using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using SystemAcApi.Features.Consultas.Shared;
using Xunit;

using ConsultarDniHandler = SystemAcApi.Features.Consultas.ConsultarDni.Handler;
using ConsultarDniQuery = SystemAcApi.Features.Consultas.ConsultarDni.Query;
using ConsultarRucHandler = SystemAcApi.Features.Consultas.ConsultarRuc.Handler;
using ConsultarRucQuery = SystemAcApi.Features.Consultas.ConsultarRuc.Query;

namespace SystemAc.UnitTests;

public class ConsultasApisPeruTests
{
    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        : HttpMessageHandler
    {
        public Uri? LastRequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequestUri = request.RequestUri;
            return Task.FromResult(responder(request));
        }
    }

    private static ApisPeruClient CreateClient(string? token, Func<HttpRequestMessage, HttpResponseMessage> responder, out StubHttpMessageHandler stub)
    {
        stub = new StubHttpMessageHandler(responder);
        var httpClient = new HttpClient(stub)
        {
            BaseAddress = new Uri("https://dniruc.apisperu.com/api/v1/")
        };

        var values = new Dictionary<string, string?>();
        if (token is not null)
        {
            values["ApisPeru"] = token;
        }

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        return new ApisPeruClient(httpClient, config);
    }

    [Fact]
    public async Task ConsultarDni_ReturnsMappedPerson_WhenApisPeruSucceeds()
    {
        var client = CreateClient(
            "secret-token-123",
            _ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"dni":"42948117","nombres":"JOSE WILLIANS","apellidoPaterno":"NAVARRO","apellidoMaterno":"YOVERA","codVerifica":"7"}""",
                    Encoding.UTF8,
                    "application/json")
            },
            out var stub);

        var handler = new ConsultarDniHandler(client);
        var res = await handler.ExecuteAsync(new ConsultarDniQuery(" 42948117 "), CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.Equal("42948117", res.Payload!.Dni);
        Assert.Equal("JOSE WILLIANS", res.Payload.Nombres);
        Assert.Equal("NAVARRO", res.Payload.ApellidoPaterno);
        Assert.Equal("YOVERA", res.Payload.ApellidoMaterno);
        Assert.Equal("JOSE WILLIANS NAVARRO YOVERA", res.Payload.NombreCompleto);
        Assert.Equal("7", res.Payload.CodVerifica);
        Assert.Equal("https://dniruc.apisperu.com/api/v1/dni/42948117?token=secret-token-123", stub.LastRequestUri?.ToString());
    }

    [Fact]
    public async Task ConsultarRuc_ReturnsMappedCompany_WhenApisPeruSucceeds()
    {
        var client = CreateClient(
            "secret-token-123",
            _ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"ruc":"20601138572","razonSocial":"EMPRESA EJEMPLO S.A.C.","nombreComercial":"EJEMPLO","estado":"ACTIVO","condicion":"HABIDO","direccion":"AV. EJEMPLO 123","departamento":"LIMA","provincia":"LIMA","distrito":"MIRAFLORES","ubigeo":"150122"}""",
                    Encoding.UTF8,
                    "application/json")
            },
            out var stub);

        var handler = new ConsultarRucHandler(client);
        var res = await handler.ExecuteAsync(new ConsultarRucQuery("20601138572"), CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.Equal("20601138572", res.Payload!.Ruc);
        Assert.Equal("EMPRESA EJEMPLO S.A.C.", res.Payload.RazonSocial);
        Assert.Equal("EJEMPLO", res.Payload.NombreComercial);
        Assert.Equal("ACTIVO", res.Payload.Estado);
        Assert.Equal("HABIDO", res.Payload.Condicion);
        Assert.Equal("AV. EJEMPLO 123", res.Payload.Direccion);
        Assert.Equal("150122", res.Payload.Ubigeo);
        Assert.Equal("https://dniruc.apisperu.com/api/v1/ruc/20601138572?token=secret-token-123", stub.LastRequestUri?.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("1234abcd")]
    public async Task ConsultarDni_RejectsInvalidFormat_WithoutCallingHttp(string invalidDni)
    {
        var called = false;
        var client = CreateClient("secret-token-123", _ =>
        {
            called = true;
            return new HttpResponseMessage(HttpStatusCode.OK);
        }, out _);

        var handler = new ConsultarDniHandler(client);
        var res = await handler.ExecuteAsync(new ConsultarDniQuery(invalidDni), CancellationToken.None);

        Assert.True(res.IsFailure);
        Assert.False(called);
    }

    [Theory]
    [InlineData("")]
    [InlineData("2060113857")]
    [InlineData("206011385721")]
    [InlineData("2060113857A")]
    public async Task ConsultarRuc_RejectsInvalidFormat_WithoutCallingHttp(string invalidRuc)
    {
        var called = false;
        var client = CreateClient("secret-token-123", _ =>
        {
            called = true;
            return new HttpResponseMessage(HttpStatusCode.OK);
        }, out _);

        var handler = new ConsultarRucHandler(client);
        var res = await handler.ExecuteAsync(new ConsultarRucQuery(invalidRuc), CancellationToken.None);

        Assert.True(res.IsFailure);
        Assert.False(called);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("*")]
    public async Task ConsultarDni_ReturnsError_WhenTokenNotConfigured(string? token)
    {
        var called = false;
        var client = CreateClient(token, _ =>
        {
            called = true;
            return new HttpResponseMessage(HttpStatusCode.OK);
        }, out _);

        var handler = new ConsultarDniHandler(client);
        var res = await handler.ExecuteAsync(new ConsultarDniQuery("42948117"), CancellationToken.None);

        Assert.True(res.IsFailure);
        Assert.Contains("no está configurado", res.Message);
        Assert.False(called);
    }

    [Fact]
    public async Task ConsultarDni_ReturnsApiMessage_WhenApisPeruReturnsSuccessFalse()
    {
        var client = CreateClient(
            "secret-token-123",
            _ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"success":false,"message":"No se encontraron resultados."}""",
                    Encoding.UTF8,
                    "application/json")
            },
            out _);

        var handler = new ConsultarDniHandler(client);
        var res = await handler.ExecuteAsync(new ConsultarDniQuery("00000000"), CancellationToken.None);

        Assert.True(res.IsFailure);
        Assert.Equal("No se encontraron resultados.", res.Message);
    }
}
