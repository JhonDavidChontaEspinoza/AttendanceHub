using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Requisiciones.GetById;

public static class Endpoint
{
    public static WebApplication MapGetByIdRequisicionesEndpoint(this WebApplication app)
    {
        app.MapGet("/api/v1/requisiciones/{id:long}", async (long id, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Query(id), ct);
            return result.ToHttpResult();
        })
        .WithName("GetRequisicionById")
        .WithTags("Requisiciones");

        return app;
    }
}
