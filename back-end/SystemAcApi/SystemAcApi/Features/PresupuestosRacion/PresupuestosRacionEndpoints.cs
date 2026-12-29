using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.PresupuestosRacion.Create;
using SystemAcApi.Features.PresupuestosRacion.List;
using SystemAcApi.Features.PresupuestosRacion.Update;

namespace SystemAcApi.Features.PresupuestosRacion;

public static class PresupuestosRacionEndpoints
{
    public static WebApplication MapPresupuestosRacionEndpoints(this WebApplication app)
    {
        app.MapCreatePresupuestosRacionEndpoint();
        app.MapUpdatePresupuestosRacionEndpoint();
        app.MapListPresupuestosRacionEndpoint();
        return app;
    }
}
