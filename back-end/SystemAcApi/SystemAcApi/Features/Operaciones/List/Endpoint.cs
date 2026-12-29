using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Operaciones.List;

public static class Endpoint
{
    public static WebApplication MapListOperacionesEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/operaciones")
            .WithName("ListOperaciones")
            .WithTags("Operaciones");

        return app;
    }
}
