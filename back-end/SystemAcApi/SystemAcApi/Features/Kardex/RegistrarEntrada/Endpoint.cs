using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Kardex.RegistrarEntrada;

public static class Endpoint
{
    public static WebApplication MapRegistrarEntradaEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/movimientos/entradas")
            .WithName("RegistrarEntrada")
            .WithTags("Kardex");

        return app;
    }
}
