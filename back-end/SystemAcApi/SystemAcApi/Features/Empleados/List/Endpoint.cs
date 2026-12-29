using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Features.Empleados.List;

public static class Endpoint
{
    public static WebApplication MapListEmpleadosEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/empleados")
            .WithName("ListEmpleados")
            .WithTags("Empleados");

        return app;
    }
}
