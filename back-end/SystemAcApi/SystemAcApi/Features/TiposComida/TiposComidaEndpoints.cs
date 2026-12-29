using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.TiposComida.List;

namespace SystemAcApi.Features.TiposComida;

public static class TiposComidaEndpoints
{
    public static WebApplication MapTiposComidaEndpoints(this WebApplication app)
    {
        app.MapListTiposComidaEndpoint();
        return app;
    }
}
