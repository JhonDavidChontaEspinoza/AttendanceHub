using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Features.Almacenes.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Almacenes.Update;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        AlmacenRules.Validate(command.Body.Nombre, command.Body.CodigoSunat);

        var entity = await dbContext.Almacenes.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (entity is null)
        {
            return Error("Almacén no encontrado.");
        }

        var userName = currentUser?.UserName;
        entity.Nombre = command.Body.Nombre.Trim();
        entity.CodigoSunat = command.Body.CodigoSunat.Trim();
        entity.ModificadoEn = DateTime.UtcNow;
        entity.ModificadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.Nombre, entity.CodigoSunat, entity.Activo));
    }
}
