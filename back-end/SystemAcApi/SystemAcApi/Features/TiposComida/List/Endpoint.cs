using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.TiposComida.List;

public static class Endpoint
{
    public static WebApplication MapListTiposComidaEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/tipos-comida")
            .WithName("ListTiposComida")
            .WithTags("TiposComida");

        return app;
    }
}
