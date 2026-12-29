using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Features.Productos.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Productos.Update;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var input = command.Body;
        ProductoRules.Validate(input.Codigo, input.Nombre, input.Precio, input.UnidadMedidaId, input.CategoriaId);

        var entity = await dbContext.Productos.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (entity is null)
        {
            return Error("Producto no encontrado.");
        }

        var userName = currentUser?.UserName;
        entity.Codigo = input.Codigo.Trim();
        entity.Nombre = input.Nombre.Trim();
        entity.PrecioReferencia = input.Precio;
        entity.UnidadMedidaId = input.UnidadMedidaId;
        entity.CategoriaId = input.CategoriaId;
        entity.ModificadoEn = DateTime.UtcNow;
        entity.ModificadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.Codigo, entity.Nombre, entity.PrecioReferencia, entity.UnidadMedidaId, entity.CategoriaId, entity.Activo));
    }
}
