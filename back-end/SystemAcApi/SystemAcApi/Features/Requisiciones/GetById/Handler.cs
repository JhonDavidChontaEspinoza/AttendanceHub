using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Requisiciones.GetById;

public sealed class Handler(AppDbContext dbContext) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var req = await dbContext.Requisiciones.AsNoTracking()
            .Where(x => x.Id == query.Id)
            .Select(x => new Response(
                x.Id,
                x.Tipo,
                x.Estado,
                x.FechaSolicitud,
                x.FechaProduccion,
                x.OperacionId,
                x.Operacion.Nombre,
                x.AlmacenId,
                x.Almacen.Nombre,
                x.MotivoEspecial,
                x.AprobadoPor,
                x.DespachadoPor,
                x.Comidas.Where(c => !c.Anulada).Select(c => new ComidaDetalleResponse(
                    c.TipoComidaId,
                    c.TipoComida.Nombre,
                    c.Raciones,
                    c.PresupuestoRacion
                )).ToList(),
                x.Detalles.Select(d => new LineaDetalleResponse(
                    d.ProductoId,
                    d.Producto.Codigo,
                    d.Producto.Nombre,
                    d.Producto.UnidadMedida.CodigoComercial,
                    d.CostoUnitario,
                    d.CantidadDesayuno,
                    d.CantidadAlmuerzo,
                    d.CantidadCena,
                    d.CantidadEspecial
                )).ToList()
            ))
            .FirstOrDefaultAsync(ct);

        if (req is null)
        {
            return Error("Requisición no encontrada.");
        }

        return Success(req);
    }
}
