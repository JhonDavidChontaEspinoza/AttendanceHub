using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.UnidadesMedida.Create;
using SystemAcApi.Features.UnidadesMedida.Delete;
using SystemAcApi.Features.UnidadesMedida.List;
using SystemAcApi.Features.UnidadesMedida.Update;

namespace SystemAcApi.Features.UnidadesMedida;

public static class UnidadesMedidaEndpoints
{
    public static WebApplication MapUnidadesMedidaEndpoints(this WebApplication app)
    {
        app.MapCreateUnidadesMedidaEndpoint();
        app.MapUpdateUnidadesMedidaEndpoint();
        app.MapDeleteUnidadesMedidaEndpoint();
        app.MapListUnidadesMedidaEndpoint();
        return app;
    }
}
