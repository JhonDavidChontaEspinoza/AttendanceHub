using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Kardex.ConsultarStockValorizado;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var queryable = dbContext.SaldosProductoAlmacen.AsNoTracking();

        if (query.AlmacenId.HasValue)
        {
            queryable = queryable.Where(s => s.AlmacenId == query.AlmacenId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            queryable = queryable.Where(s =>
                s.Producto.Codigo.ToLower().Contains(search) ||
                s.Producto.Nombre.ToLower().Contains(search));
        }

        var list = await queryable
            .OrderBy(s => s.Producto.Codigo)
            .Select(s => new
            {
                s.ProductoId,
                s.Producto.Codigo,
                s.Producto.Nombre,
                Udm = s.Producto.UnidadMedida.CodigoComercial,
                s.Stock,
                s.CostoPromedio,
                s.AlmacenId,
                AlmacenNombre = s.Almacen.Nombre
            })
            .ToListAsync(ct);

        var items = list.Select(s => new StockValorizadoItem(
            s.ProductoId,
            s.Codigo,
            s.Nombre,
            s.Udm ?? "UND",
            s.Stock,
            s.CostoPromedio,
            decimal.Round(s.Stock * s.CostoPromedio, 2),
            s.AlmacenId,
            s.AlmacenNombre
        )).ToList();

        var totalValorizado = items.Sum(x => x.TotalCostoValorizado);
        var totalStock = items.Sum(x => x.StockFisico);

        return Success(new Response(totalValorizado, totalStock, items.Count, items));
    }
}
