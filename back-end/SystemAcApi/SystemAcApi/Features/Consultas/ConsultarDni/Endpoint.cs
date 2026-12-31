using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Consultas.ConsultarDni;

public static class Endpoint
{
    public static WebApplication MapConsultarDniEndpoint(this WebApplication app)
    {
        app.MapGet("/api/v1/consultas/dni/{dni}", async (string dni, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Query(dni), ct);
            return result.ToHttpResult();
        })
        .WithName("ConsultarDni")
        .WithTags("Consultas");

        return app;
    }
}
