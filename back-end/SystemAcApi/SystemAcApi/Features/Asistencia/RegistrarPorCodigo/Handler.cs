using Microsoft.EntityFrameworkCore;
using MinimalCqrs;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Features.Asistencia.Shared;
using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Features.Asistencia.RegistrarPorCodigo;

public sealed class Handler(AppDbContext dbContext, ICurrentUserService? currentUser = null) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        var validationError = AsistenciaRules.ValidateRegistro(command.Codigo, command.TipoMarcacion, command.Notas);
        if (validationError is not null)
        {
            return Error(validationError);
        }

        var codigo = command.Codigo.Trim();

        var empleado = await dbContext.Empleados
            .FirstOrDefaultAsync(x => x.Activo && (x.CodigoRfid == codigo || x.NumeroDocumento == codigo), ct);

        if (empleado is null)
        {
            return Error($"No se encontró ningún empleado activo con el DNI o código RFID '{codigo}'.");
        }

        long? terminalId = null;
        long? operacionId = empleado.OperacionId;

        if (command.TerminalId.HasValue)
        {
            var terminal = await dbContext.TerminalesMarcacion
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == command.TerminalId.Value && x.Activo, ct);

            if (terminal is null)
            {
                return Error("El terminal de marcación seleccionado no existe o está inactivo.");
            }

            terminalId = terminal.Id;
            operacionId ??= terminal.OperacionId;
        }

        var nowUtc = DateTime.UtcNow;
        var fechaJornada = AsistenciaRules.GetLimaDate(nowUtc);

        if (AsistenciaRules.EsUnicaPorJornada(command.TipoMarcacion))
        {
            var yaRegistradaHoy = await dbContext.MarcacionesAsistencia
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Activo &&
                    x.EmpleadoId == empleado.Id &&
                    x.FechaJornada == fechaJornada &&
                    x.TipoMarcacion == command.TipoMarcacion,
                    ct);

            if (yaRegistradaHoy)
            {
                var tipoLabel = AsistenciaRules.GetTipoLabel(command.TipoMarcacion);
                return Error($"El empleado {empleado.Nombres} {empleado.Apellidos} ya registró su {tipoLabel} el día de hoy ({fechaJornada:dd/MM/yyyy}).");
            }
        }
        else
        {
            var antiReboteLimite = nowUtc.AddSeconds(-AsistenciaRules.SegundosAntiRebote);

            var duplicadoReciente = await dbContext.MarcacionesAsistencia
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Activo &&
                    x.EmpleadoId == empleado.Id &&
                    x.TipoMarcacion == command.TipoMarcacion &&
                    x.FechaHoraUtc >= antiReboteLimite,
                    ct);

            if (duplicadoReciente)
            {
                return Error($"Marcación duplicada para {empleado.Nombres} {empleado.Apellidos}. Espere unos segundos antes de volver a marcar.");
            }
        }

        var metodo = empleado.CodigoRfid == codigo
            ? MetodoIdentificacion.Rfid
            : (command.MetodoIdentificacion ?? MetodoIdentificacion.Documento);

        var userName = currentUser?.UserName;
        var horaEntradaComputadaUtc = AsistenciaRules.ComputeHoraEntradaUtc(nowUtc, command.TipoMarcacion);

        var entity = new MarcacionAsistencia
        {
            EmpleadoId = empleado.Id,
            TerminalId = terminalId,
            OperacionId = operacionId,
            TipoMarcacion = command.TipoMarcacion,
            MetodoIdentificacion = metodo,
            CodigoLeido = codigo,
            FechaHoraUtc = nowUtc,
            HoraEntradaComputadaUtc = horaEntradaComputadaUtc,
            FechaJornada = fechaJornada,
            Notas = string.IsNullOrWhiteSpace(command.Notas) ? null : command.Notas.Trim(),
            EsAlerta = command.TipoMarcacion == TipoMarcacion.Emergencia,
            CreadoPor = !string.IsNullOrWhiteSpace(userName) ? userName : "system"
        };

        dbContext.MarcacionesAsistencia.Add(entity);
        await dbContext.SaveChangesAsync(ct);

        return Success(new Response(
            entity.Id,
            empleado.Id,
            empleado.NumeroDocumento,
            $"{empleado.Nombres} {empleado.Apellidos}",
            empleado.Cargo,
            entity.TipoMarcacion,
            entity.MetodoIdentificacion,
            entity.FechaHoraUtc,
            entity.HoraEntradaComputadaUtc,
            entity.FechaJornada,
            entity.Notas,
            entity.EsAlerta));
    }
}
