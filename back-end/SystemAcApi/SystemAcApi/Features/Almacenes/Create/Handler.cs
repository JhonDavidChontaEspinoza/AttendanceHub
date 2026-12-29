using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Features.Almacenes.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Almacenes.Create;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        AlmacenRules.Validate(command.Nombre, command.CodigoSunat);
        var userName = currentUser?.UserName;
        var entity = new Almacen
        {
            Nombre = command.Nombre.Trim(),
            CodigoSunat = command.CodigoSunat.Trim(),
            CreadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system"
        };

        dbContext.Almacenes.Add(entity);
        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.Nombre, entity.CodigoSunat, entity.Activo));
    }
}
