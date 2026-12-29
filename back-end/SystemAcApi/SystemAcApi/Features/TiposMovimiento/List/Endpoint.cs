using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.TiposMovimiento.List;

public static class Endpoint
{
    public static WebApplication MapListTiposMovimientoEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/tipos-movimiento")
            .WithName("ListTiposMovimiento")
            .WithTags("TiposMovimiento");

        return app;
    }
}
