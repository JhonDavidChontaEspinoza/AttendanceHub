using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Categorias.List;

public static class Endpoint
{
    public static WebApplication MapListCategoriasEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/categorias")
            .WithName("ListCategorias")
            .WithTags("Categorias");

        return app;
    }
}
