using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Empleados.Create;

public static class Endpoint
{
    public static WebApplication MapCreateEmpleadoEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/empleados")
            .WithName("CreateEmpleado")
            .WithTags("Empleados");

        return app;
    }
}
