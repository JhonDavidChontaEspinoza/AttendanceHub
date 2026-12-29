using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Kardex.CerrarPeriodo;

public static class Endpoint
{
    public static WebApplication MapCerrarPeriodoEndpoint(this WebApplication app)
    {
        app.MapPost("/api/v1/periodos/{anio:int}/{mes:int}/cerrar", async (int anio, int mes, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(anio, mes), ct);
            return result.ToHttpResult();
        })
        .WithName("CerrarPeriodo")
        .WithTags("Kardex");

        return app;
    }
}
