using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.PresupuestosRacion.Update;

public static class Endpoint
{
    public static WebApplication MapUpdatePresupuestosRacionEndpoint(this WebApplication app)
    {
        app.MapPut("/api/v1/presupuestos-racion/{id:long}", async (long id, PresupuestoInput body, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id, body), ct);
            return result.ToHttpResult();
        })
        .WithName("UpdatePresupuestoRacion")
        .WithTags("PresupuestosRacion");

        return app;
    }
}
