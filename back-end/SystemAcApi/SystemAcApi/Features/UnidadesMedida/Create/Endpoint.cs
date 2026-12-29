using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.UnidadesMedida.Create;

public static class Endpoint
{
    public static WebApplication MapCreateUnidadesMedidaEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/unidades-medida")
            .WithName("CreateUnidadMedida")
            .WithTags("UnidadesMedida");

        return app;
    }
}
