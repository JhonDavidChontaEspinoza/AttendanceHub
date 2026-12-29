using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Productos.List;

public static class Endpoint
{
    public static WebApplication MapListProductosEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/productos")
            .WithName("ListProductos")
            .WithTags("Productos");

        return app;
    }
}
