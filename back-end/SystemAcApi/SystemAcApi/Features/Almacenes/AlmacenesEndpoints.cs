using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Almacenes.Create;
using SystemAcApi.Features.Almacenes.Delete;
using SystemAcApi.Features.Almacenes.List;
using SystemAcApi.Features.Almacenes.Update;

namespace SystemAcApi.Features.Almacenes;

public static class AlmacenesEndpoints
{
    public static WebApplication MapAlmacenesEndpoints(this WebApplication app)
    {
        app.MapCreateAlmacenesEndpoint();
        app.MapUpdateAlmacenesEndpoint();
        app.MapDeleteAlmacenesEndpoint();
        app.MapListAlmacenesEndpoint();
        return app;
    }
}
