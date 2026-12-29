using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Categorias.Create;

public static class Endpoint
{
    public static WebApplication MapCreateCategoriasEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/categorias")
            .WithName("CreateCategoria")
            .WithTags("Categorias");

        return app;
    }
}
