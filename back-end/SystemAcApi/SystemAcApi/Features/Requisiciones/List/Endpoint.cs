using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Requisiciones.List;

public static class Endpoint
{
    public static WebApplication MapListRequisicionesEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/requisiciones")
            .WithName("ListRequisiciones")
            .WithTags("Requisiciones");

        return app;
    }
}
