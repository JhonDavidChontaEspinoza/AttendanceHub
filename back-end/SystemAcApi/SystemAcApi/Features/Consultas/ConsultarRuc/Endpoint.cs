using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Consultas.ConsultarRuc;

public static class Endpoint
{
    public static WebApplication MapConsultarRucEndpoint(this WebApplication app)
    {
        app.MapGet("/api/v1/consultas/ruc/{ruc}", async (string ruc, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Query(ruc), ct);
            return result.ToHttpResult();
        })
        .WithName("ConsultarRuc")
        .WithTags("Consultas");

        return app;
    }
}
