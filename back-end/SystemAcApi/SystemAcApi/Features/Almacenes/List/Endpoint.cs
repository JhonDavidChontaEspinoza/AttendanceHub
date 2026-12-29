using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Almacenes.List;

public static class Endpoint
{
    public static WebApplication MapListAlmacenesEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/almacenes")
            .WithName("ListAlmacenes")
            .WithTags("Almacenes");

        return app;
    }
}
