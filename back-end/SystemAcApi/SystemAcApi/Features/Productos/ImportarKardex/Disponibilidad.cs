using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Productos.ImportarKardex.Disponibilidad;

public sealed record Query : IQuery<IHandlerResponse<Response>>;

public sealed record Response(bool PuedeImportar, int TotalProductos, int TotalMovimientos, string? Motivo);

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var totalProductos = await dbContext.Productos.CountAsync(ct);
        var totalMovimientos = await dbContext.MovimientosCabecera.CountAsync(ct);

        var puedeImportar = totalProductos == 0 && totalMovimientos == 0;
        string? motivo = null;

        if (!puedeImportar)
        {
            motivo = $"La base de datos ya contiene {totalProductos} producto(s) y {totalMovimientos} movimiento(s). La importación inicial solo se permite con el catálogo y movimientos vacíos.";
        }

        return Success(new Response(puedeImportar, totalProductos, totalMovimientos, motivo));
    }
}

public static class Endpoint
{
    public static WebApplication MapDisponibilidadImportarKardexEndpoint(this WebApplication app)
    {
        app.MapGetHandler<Query, Response>("/api/v1/productos/importar-kardex/disponibilidad")
            .WithName("ConsultarDisponibilidadImportarKardex")
            .WithTags("Productos");

        return app;
    }
}
