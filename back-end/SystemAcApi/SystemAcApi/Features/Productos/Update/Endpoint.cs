using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Productos.Update;

public static class Endpoint
{
    public static WebApplication MapUpdateProductosEndpoint(this WebApplication app)
    {
        app.MapPut("/api/v1/productos/{id:long}", async (long id, ProductoInput body, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id, body), ct);
            return result.ToHttpResult();
        })
        .WithName("UpdateProducto")
        .WithTags("Productos");

        return app;
    }
}
