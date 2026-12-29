using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Almacenes.Create;

public static class Endpoint
{
    public static WebApplication MapCreateAlmacenesEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/almacenes")
            .WithName("CreateAlmacen")
            .WithTags("Almacenes");

        return app;
    }
}
