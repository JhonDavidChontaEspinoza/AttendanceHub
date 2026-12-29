using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.UnidadesMedida.Update;

public static class Endpoint
{
    public static WebApplication MapUpdateUnidadesMedidaEndpoint(this WebApplication app)
    {
        app.MapPut("/api/v1/unidades-medida/{id:long}", async (long id, UnidadMedidaInput body, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id, body), ct);
            return result.ToHttpResult();
        })
        .WithName("UpdateUnidadMedida")
        .WithTags("UnidadesMedida");

        return app;
    }
}
