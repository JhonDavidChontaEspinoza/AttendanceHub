using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Requisiciones.Create;

public static class Endpoint
{
    public static WebApplication MapCreateRequisicionesEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/requisiciones")
            .WithName("CreateRequisicion")
            .WithTags("Requisiciones");

        return app;
    }
}
