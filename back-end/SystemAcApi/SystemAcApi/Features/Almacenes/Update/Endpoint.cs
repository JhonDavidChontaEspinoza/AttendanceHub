using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Almacenes.Update;

public static class Endpoint
{
    public static WebApplication MapUpdateAlmacenesEndpoint(this WebApplication app)
    {
        app.MapPut("/api/v1/almacenes/{id:long}", async (long id, AlmacenInput body, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id, body), ct);
            return result.ToHttpResult();
        })
        .WithName("UpdateAlmacen")
        .WithTags("Almacenes");

        return app;
    }
}
