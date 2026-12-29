using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Kardex.RegistrarTransferencia;

public static class Endpoint
{
    public static WebApplication MapRegistrarTransferenciaEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/movimientos/transferencias")
            .WithName("RegistrarTransferencia")
            .WithTags("Kardex");

        return app;
    }
}
