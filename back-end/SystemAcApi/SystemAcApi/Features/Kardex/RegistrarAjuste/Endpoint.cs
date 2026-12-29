using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Kardex.RegistrarAjuste;

public static class Endpoint
{
    public static WebApplication MapRegistrarAjusteEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/movimientos/ajustes")
            .WithName("RegistrarAjuste")
            .WithTags("Kardex");

        return app;
    }
}
