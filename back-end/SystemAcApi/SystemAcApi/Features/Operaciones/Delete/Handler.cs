using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Operaciones.Delete;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var entity = await dbContext.OperacionesCampamento.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (entity is null)
        {
            return Error("Operación no encontrada.");
        }

        var userName = currentUser?.UserName;
        entity.Activo = false;
        entity.ModificadoEn = DateTime.UtcNow;
        entity.ModificadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system";

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(true));
    }
}
