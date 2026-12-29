using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.UnidadesMedida.Delete;

public static class Endpoint
{
    public static WebApplication MapDeleteUnidadesMedidaEndpoint(this WebApplication app)
    {
        app.MapDelete("/api/v1/unidades-medida/{id:long}", async (long id, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id), ct);
            return result.ToHttpResult();
        })
        .WithName("DeleteUnidadMedida")
        .WithTags("UnidadesMedida");

        return app;
    }
}
