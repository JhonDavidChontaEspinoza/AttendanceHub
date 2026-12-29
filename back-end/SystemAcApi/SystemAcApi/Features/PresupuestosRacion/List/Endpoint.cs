using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.PresupuestosRacion.List;

public static class Endpoint
{
    public static WebApplication MapListPresupuestosRacionEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/presupuestos-racion")
            .WithName("ListPresupuestosRacion")
            .WithTags("PresupuestosRacion");

        return app;
    }
}
