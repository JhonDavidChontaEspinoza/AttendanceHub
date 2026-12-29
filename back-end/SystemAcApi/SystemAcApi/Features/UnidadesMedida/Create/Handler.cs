using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Features.UnidadesMedida.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.UnidadesMedida.Create;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        UnidadMedidaRules.Validate(command.CodigoSunat, command.CodigoComercial, command.Nombre);
        var userName = currentUser?.UserName;

        var entity = new UnidadMedida
        {
            CodigoSunat = command.CodigoSunat.Trim().ToUpperInvariant(),
            CodigoComercial = command.CodigoComercial.Trim().ToUpperInvariant(),
            Nombre = command.Nombre.Trim(),
            CreadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system"
        };

        dbContext.UnidadesMedida.Add(entity);
        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.CodigoSunat, entity.CodigoComercial, entity.Nombre, entity.Activo));
    }
}
