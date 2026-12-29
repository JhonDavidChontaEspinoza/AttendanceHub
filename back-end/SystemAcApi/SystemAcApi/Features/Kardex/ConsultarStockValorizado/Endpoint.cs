using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Kardex.ConsultarStockValorizado;

public static class Endpoint
{
    public static WebApplication MapConsultarStockValorizadoEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/kardex/stock-valorizado")
            .WithName("ConsultarStockValorizado")
            .WithTags("Kardex");

        return app;
    }
}
