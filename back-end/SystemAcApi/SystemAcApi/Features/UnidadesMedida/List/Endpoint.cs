using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.UnidadesMedida.List;

public static class Endpoint
{
    public static WebApplication MapListUnidadesMedidaEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/unidades-medida")
            .WithName("ListUnidadesMedida")
            .WithTags("UnidadesMedida");

        return app;
    }
}
