using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Operaciones.Create;
using SystemAcApi.Features.Operaciones.Delete;
using SystemAcApi.Features.Operaciones.List;
using SystemAcApi.Features.Operaciones.Update;

namespace SystemAcApi.Features.Operaciones;

public static class OperacionesEndpoints
{
    public static WebApplication MapOperacionesEndpoints(this WebApplication app)
    {
        app.MapCreateOperacionesEndpoint();
        app.MapUpdateOperacionesEndpoint();
        app.MapDeleteOperacionesEndpoint();
        app.MapListOperacionesEndpoint();
        return app;
    }
}
