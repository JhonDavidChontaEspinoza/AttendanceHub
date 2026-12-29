using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.TiposMovimiento.List;

namespace SystemAcApi.Features.TiposMovimiento;

public static class TiposMovimientoEndpoints
{
    public static WebApplication MapTiposMovimientoEndpoints(this WebApplication app)
    {
        app.MapListTiposMovimientoEndpoint();
        return app;
    }
}
