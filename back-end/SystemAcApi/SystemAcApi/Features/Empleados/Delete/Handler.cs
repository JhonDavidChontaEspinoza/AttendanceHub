using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Empleados.Delete;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var entity = await dbContext.Empleados.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (entity is null)
        {
            return Error("Empleado no encontrado.");
        }

        var userName = currentUser?.UserName;
        entity.Activo = false;
        entity.ModificadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system";
        entity.ModificadoEn = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(true));
    }
}
