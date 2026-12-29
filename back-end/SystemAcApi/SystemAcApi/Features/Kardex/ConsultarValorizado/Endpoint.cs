using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Kardex.ConsultarValorizado;

public static class Endpoint
{
    public static WebApplication MapConsultarValorizadoEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/kardex/valorizado")
            .WithName("ConsultarKardexValorizado")
            .WithTags("Kardex");

        return app;
    }
}
