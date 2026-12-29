using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Features.Operaciones.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Operaciones.Create;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        OperacionRules.Validate(command.Codigo, command.Nombre);
        var userName = currentUser?.UserName;

        var entity = new OperacionCampamento
        {
            Codigo = command.Codigo.Trim().ToUpperInvariant(),
            Nombre = command.Nombre.Trim(),
            CreadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system"
        };

        dbContext.OperacionesCampamento.Add(entity);
        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.Codigo, entity.Nombre, entity.Activo));
    }
}
