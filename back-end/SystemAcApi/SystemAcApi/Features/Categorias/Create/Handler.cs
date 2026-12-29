using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Features.Categorias.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Categorias.Create;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        CategoriaRules.Validate(command.Nombre);
        var userName = currentUser?.UserName;

        var entity = new Categoria
        {
            Nombre = command.Nombre.Trim(),
            Descripcion = command.Descripcion?.Trim(),
            CreadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system"
        };

        dbContext.Categorias.Add(entity);
        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.Nombre, entity.Descripcion, entity.Activo));
    }
}
