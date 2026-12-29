using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Features.Operaciones.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Operaciones.Update;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        OperacionRules.Validate(command.Body.Codigo, command.Body.Nombre);

        var entity = await dbContext.OperacionesCampamento.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (entity is null)
        {
            return Error("Operación no encontrada.");
        }

        var userName = currentUser?.UserName;

        entity.Codigo = command.Body.Codigo.Trim().ToUpperInvariant();
        entity.Nombre = command.Body.Nombre.Trim();
        entity.ModificadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system";
        entity.ModificadoEn = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.Codigo, entity.Nombre, entity.Activo));
    }
}
