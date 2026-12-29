using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Kardex.ConsultarFisico;

public static class Endpoint
{
    public static WebApplication MapConsultarFisicoEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/kardex/fisico")
            .WithName("ConsultarKardexFisico")
            .WithTags("Kardex");

        return app;
    }
}
