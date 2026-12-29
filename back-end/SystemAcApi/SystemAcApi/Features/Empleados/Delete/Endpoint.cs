using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Empleados.Delete;

public static class Endpoint
{
    public static WebApplication MapDeleteEmpleadoEndpoint(this WebApplication app)
    {
        app.MapDelete("/api/v1/empleados/{id:long}", async (long id, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id), ct);
            return result.ToHttpResult();
        })
        .WithName("DeleteEmpleado")
        .WithTags("Empleados");

        return app;
    }
}
