using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Empleados.Update;

public static class Endpoint
{
    public static WebApplication MapUpdateEmpleadoEndpoint(this WebApplication app)
    {
        app.MapPut("/api/v1/empleados/{id:long}", async (long id, EmpleadoInput body, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id, body), ct);
            return result.ToHttpResult();
        })
        .WithName("UpdateEmpleado")
        .WithTags("Empleados");

        return app;
    }
}
