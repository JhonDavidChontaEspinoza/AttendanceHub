using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;

namespace SystemAcApi.Features.Categorias.Update;

public static class Endpoint
{
    public static WebApplication MapUpdateCategoriasEndpoint(this WebApplication app)
    {
        app.MapPut("/api/v1/categorias/{id:long}", async (long id, CategoriaInput body, IServiceResolver resolver, IServiceProvider sp, CancellationToken ct) =>
        {
            var handler = (Handler)resolver.CreateInstance(typeof(Handler), sp);
            var result = await handler.ExecuteAsync(new Command(id, body), ct);
            return result.ToHttpResult();
        })
        .WithName("UpdateCategoria")
        .WithTags("Categorias");

        return app;
    }
}
