using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Requisiciones.Update;

public static class Endpoint
{
    public static WebApplication MapUpdateRequisicionesEndpoint(this WebApplication app)
    {
        app.MapPut("/api/v1/requisiciones/{id:long}", async (long id, RequisicionUpdateInput body, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id, body), ct);
            return result.ToHttpResult();
        })
        .WithName("UpdateRequisicion")
        .WithTags("Requisiciones");

        return app;
    }
}
