using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Asistencia.ListarRecientes;

public static class Endpoint
{
    public static WebApplication MapListarRecientesEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/asistencia/marcaciones/recientes")
            .WithName("ListarMarcacionesRecientes")
            .WithTags("Asistencia");

        return app;
    }
}
