using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Features.Empleados.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Empleados.Create;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var validationError = EmpleadoRules.Validate(
            command.TipoDocumento,
            command.NumeroDocumento,
            command.CodigoRfid,
            command.Nombres,
            command.Apellidos);

        if (validationError is not null)
        {
            return Error(validationError);
        }

        var doc = command.NumeroDocumento.Trim();
        var rfid = EmpleadoRules.NormalizeRfid(command.CodigoRfid);

        if (await dbContext.Empleados.AnyAsync(x => x.NumeroDocumento == doc, ct))
        {
            return Error($"Ya existe un empleado con el documento '{doc}'.");
        }

        if (rfid is not null && await dbContext.Empleados.AnyAsync(x => x.CodigoRfid == rfid, ct))
        {
            return Error($"El código RFID '{rfid}' ya está asignado a otro empleado.");
        }

        if (command.OperacionId.HasValue &&
            !await dbContext.OperacionesCampamento.AnyAsync(x => x.Id == command.OperacionId.Value && x.Activo, ct))
        {
            return Error("La operación seleccionada no existe o está inactiva.");
        }

        var userName = currentUser?.UserName;

        var entity = new Empleado
        {
            TipoDocumento = command.TipoDocumento,
            NumeroDocumento = doc,
            CodigoRfid = rfid,
            Nombres = command.Nombres.Trim(),
            Apellidos = command.Apellidos.Trim(),
            Cargo = string.IsNullOrWhiteSpace(command.Cargo) ? null : command.Cargo.Trim(),
            OperacionId = command.OperacionId,
            CreadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system"
        };

        dbContext.Empleados.Add(entity);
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
