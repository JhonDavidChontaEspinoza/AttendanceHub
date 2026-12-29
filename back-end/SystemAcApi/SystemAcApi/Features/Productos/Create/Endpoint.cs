using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Productos.Create;

public static class Endpoint
{
    public static WebApplication MapCreateProductosEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/productos")
            .WithName("CreateProducto")
            .WithTags("Productos");

        return app;
    }
}
