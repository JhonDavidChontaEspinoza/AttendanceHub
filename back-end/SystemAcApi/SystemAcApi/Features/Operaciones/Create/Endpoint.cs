using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Operaciones.Create;

public static class Endpoint
{
    public static WebApplication MapCreateOperacionesEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/operaciones")
            .WithName("CreateOperacion")
            .WithTags("Operaciones");

        return app;
    }
}
