using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Requisiciones.Aprobar;

public static class Endpoint
{
    public static WebApplication MapAprobarRequisicionesEndpoint(this WebApplication app)
    {
        app.MapPost("/api/v1/requisiciones/{id:long}/aprobar", async (long id, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id), ct);
            return result.ToHttpResult();
        })
        .WithName("AprobarRequisicion")
        .WithTags("Requisiciones");

        return app;
    }
}
