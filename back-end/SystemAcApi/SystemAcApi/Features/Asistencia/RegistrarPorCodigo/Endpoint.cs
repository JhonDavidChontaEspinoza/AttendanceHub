using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Asistencia.RegistrarPorCodigo;

public static class Endpoint
{
    public static WebApplication MapRegistrarPorCodigoEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/asistencia/marcar")
            .WithName("RegistrarMarcacionAsistencia")
            .WithTags("Asistencia");

        return app;
    }
}
