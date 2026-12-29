using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Features.Productos.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Productos.Create;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        ProductoRules.Validate(command.Codigo, command.Nombre, command.Precio, command.UnidadMedidaId, command.CategoriaId);
        var userName = currentUser?.UserName;

        var entity = new Producto
        {
            Codigo = command.Codigo.Trim(),
            Nombre = command.Nombre.Trim(),
            PrecioReferencia = command.Precio,
            UnidadMedidaId = command.UnidadMedidaId,
            CategoriaId = command.CategoriaId,
            CreadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system"
        };

        dbContext.Productos.Add(entity);
        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.Codigo, entity.Nombre, entity.PrecioReferencia, entity.UnidadMedidaId, entity.CategoriaId, entity.Activo));
    }
}
