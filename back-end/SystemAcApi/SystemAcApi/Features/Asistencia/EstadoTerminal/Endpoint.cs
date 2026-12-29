using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Asistencia.EstadoTerminal;

public static class Endpoint
{
    public static WebApplication MapEstadoTerminalEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/asistencia/terminal/estado")
            .WithName("GetEstadoTerminalAsistencia")
            .WithTags("Asistencia");

        return app;
    }
}
