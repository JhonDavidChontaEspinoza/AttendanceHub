using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.PresupuestosRacion.Create;

public static class Endpoint
{
    public static WebApplication MapCreatePresupuestosRacionEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/presupuestos-racion")
            .WithName("CreatePresupuestoRacion")
            .WithTags("PresupuestosRacion");

        return app;
    }
}
