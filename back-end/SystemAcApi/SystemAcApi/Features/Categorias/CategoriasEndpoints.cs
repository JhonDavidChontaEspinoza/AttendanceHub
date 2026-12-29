using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Categorias.Create;
using SystemAcApi.Features.Categorias.Delete;
using SystemAcApi.Features.Categorias.List;
using SystemAcApi.Features.Categorias.Update;

namespace SystemAcApi.Features.Categorias;

public static class CategoriasEndpoints
{
    public static WebApplication MapCategoriasEndpoints(this WebApplication app)
    {
        app.MapCreateCategoriasEndpoint();
        app.MapUpdateCategoriasEndpoint();
        app.MapDeleteCategoriasEndpoint();
        app.MapListCategoriasEndpoint();
        return app;
    }
}
