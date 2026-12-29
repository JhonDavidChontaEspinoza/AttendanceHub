using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Features.UnidadesMedida.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.UnidadesMedida.Update;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        UnidadMedidaRules.Validate(command.Body.CodigoSunat, command.Body.CodigoComercial, command.Body.Nombre);

        var entity = await dbContext.UnidadesMedida.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (entity is null)
        {
            return Error("Unidad de medida no encontrada.");
        }

        var userName = currentUser?.UserName;

        entity.CodigoSunat = command.Body.CodigoSunat.Trim().ToUpperInvariant();
        entity.CodigoComercial = command.Body.CodigoComercial.Trim().ToUpperInvariant();
        entity.Nombre = command.Body.Nombre.Trim();
        entity.ModificadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system";
        entity.ModificadoEn = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(entity.Id, entity.CodigoSunat, entity.CodigoComercial, entity.Nombre, entity.Activo));
    }
}
