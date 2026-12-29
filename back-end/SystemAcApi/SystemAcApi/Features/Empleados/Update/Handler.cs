using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Features.Empleados.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Empleados.Update;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var validationError = EmpleadoRules.Validate(
            command.Body.TipoDocumento,
            command.Body.NumeroDocumento,
            command.Body.CodigoRfid,
            command.Body.Nombres,
            command.Body.Apellidos);

        if (validationError is not null)
        {
            return Error(validationError);
        }

        var entity = await dbContext.Empleados.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (entity is null)
        {
            return Error("Empleado no encontrado.");
        }

        var doc = command.Body.NumeroDocumento.Trim();
        var rfid = EmpleadoRules.NormalizeRfid(command.Body.CodigoRfid);

        if (await dbContext.Empleados.AnyAsync(x => x.Id != command.Id && x.NumeroDocumento == doc, ct))
        {
            return Error($"Ya existe otro empleado con el documento '{doc}'.");
        }

        if (rfid is not null && await dbContext.Empleados.AnyAsync(x => x.Id != command.Id && x.CodigoRfid == rfid, ct))
        {
            return Error($"El código RFID '{rfid}' ya está asignado a otro empleado.");
        }

        if (command.Body.OperacionId.HasValue &&
            !await dbContext.OperacionesCampamento.AnyAsync(x => x.Id == command.Body.OperacionId.Value && x.Activo, ct))
        {
            return Error("La operación seleccionada no existe o está inactiva.");
        }

        var userName = currentUser?.UserName;

        entity.TipoDocumento = command.Body.TipoDocumento;
        entity.NumeroDocumento = doc;
        entity.CodigoRfid = rfid;
        entity.Nombres = command.Body.Nombres.Trim();
        entity.Apellidos = command.Body.Apellidos.Trim();
        entity.Cargo = string.IsNullOrWhiteSpace(command.Body.Cargo) ? null : command.Body.Cargo.Trim();
        entity.OperacionId = command.Body.OperacionId;
        entity.ModificadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system";
        entity.ModificadoEn = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(
            entity.Id,
            entity.TipoDocumento,
            entity.NumeroDocumento,
            entity.CodigoRfid,
            entity.Nombres,
            entity.Apellidos,
            $"{entity.Nombres} {entity.Apellidos}",
            entity.Cargo,
            entity.OperacionId,
            entity.Activo));
    }
}
