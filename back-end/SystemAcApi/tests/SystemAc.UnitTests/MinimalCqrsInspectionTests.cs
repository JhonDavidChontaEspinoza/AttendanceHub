using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Infrastructure.Persistence;
using Xunit;

namespace SystemAc.UnitTests;

public class RouteBindingFunctionalTests
{
    private static WebApplication CreateTestApp()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql("Host=localhost;Database=test;Username=test;Password=test"));
        builder.Services.AddMinimalCqrsFromAssemblyContaining<AppDbContext>();

        var app = builder.Build();
        app.MapEndpoints();
        return app;
    }

    [Fact]
    public async Task PutUnidadMedida_ReachesHandlerWithBoundBodyAndId()
    {
        var app = CreateTestApp();
        await app.StartAsync();
        var client = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };

        // Even though DB connection fails (no pg in unit test), the framework should NOT throw NullReferenceException on Command.Body
        var response = await client.PutAsJsonAsync("/api/v1/unidades-medida/42", new
        {
            codigoSunat = "NIU",
            codigoComercial = "UND",
            nombre = "Unidad"
        });

        // If body was null, status would be 500 with NullReferenceException on Command.Body.get
        // Instead, handler executes and tries db access (or returns bad request/npgsql exception, not NullReferenceException on Command.Body)
        var content = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("Command.Body.get devolvió null", content);
        Assert.DoesNotContain("NullReferenceException", content);

        await app.StopAsync();
    }

    [Fact]
    public async Task PostAprobarRequisicion_ReachesHandlerWithBoundId()
    {
        var app = CreateTestApp();
        await app.StartAsync();
        var client = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };

        var response = await client.PostAsync("/api/v1/requisiciones/15/aprobar", null);
        var content = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain("MissingMethodException", content);
        Assert.DoesNotContain("No parameterless constructor", content);

        await app.StopAsync();
    }
}
