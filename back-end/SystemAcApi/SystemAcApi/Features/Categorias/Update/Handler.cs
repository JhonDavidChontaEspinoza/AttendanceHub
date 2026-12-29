using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Features.Categorias.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Categorias.Update;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        CategoriaRules.Validate(command.Body.Nombre);

        var entity = await dbContext.Categorias.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (entity is null)
        {
            return Error("Categoría no encontrada.");
        }

        var userName = currentUser?.UserName;
        entity.Nombre = command.Body.Nombre.Trim();
        entity.Descripcion = command.Body.Descripcion?.Trim();
        entity.ModificadoEn = DateTime.UtcNow;
        entity.ModificadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.Nombre, entity.Descripcion, entity.Activo));
    }
}
