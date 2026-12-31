using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;
using SystemAcApi.Infrastructure.Persistence.Seeders;
using Xunit;

using EmpleadoCreateHandler = SystemAcApi.Features.Empleados.Create.Handler;
using EmpleadoCreateCommand = SystemAcApi.Features.Empleados.Create.Command;
using EmpleadoUpdateHandler = SystemAcApi.Features.Empleados.Update.Handler;
using EmpleadoUpdateCommand = SystemAcApi.Features.Empleados.Update.Command;
using EmpleadoInput = SystemAcApi.Features.Empleados.Update.EmpleadoInput;
using MarcarHandler = SystemAcApi.Features.Asistencia.RegistrarPorCodigo.Handler;
using MarcarCommand = SystemAcApi.Features.Asistencia.RegistrarPorCodigo.Command;
using RecientesHandler = SystemAcApi.Features.Asistencia.ListarRecientes.Handler;
using RecientesQuery = SystemAcApi.Features.Asistencia.ListarRecientes.Query;
using EstadoHandler = SystemAcApi.Features.Asistencia.EstadoTerminal.Handler;
using EstadoQuery = SystemAcApi.Features.Asistencia.EstadoTerminal.Query;

namespace SystemAc.UnitTests;

public class AsistenciaTests
{
    private sealed class FakeCurrentUserService(string? userName) : ICurrentUserService
    {
        public string? UserName => userName;
        public long? UserId => 1;
        public long? TenantId => 1;
    }

    private static (AppDbContext Context, SqliteConnection Connection) CreateContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        return (context, connection);
    }

    [Fact]
    public async Task Empleado_CreateAndUpdate_ValidatesDniAndRfidUniqueness()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var createHandler = new EmpleadoCreateHandler(db, new FakeCurrentUserService("admin.rh"));
            var res = await createHandler.ExecuteAsync(
                new EmpleadoCreateCommand(
                    TipoDocumentoIdentidad.Dni,
                    "70894512",
                    "0012345678",
                    "Valeria",
                    "Torres",
                    "Supervisora",
                    null),
                CancellationToken.None);

            Assert.True(res.IsSuccess);
            Assert.Equal("Valeria Torres", res.Payload!.NombreCompleto);

            var dupDni = await createHandler.ExecuteAsync(
                new EmpleadoCreateCommand(
                    TipoDocumentoIdentidad.Dni,
                    "70894512",
                    "0099999999",
                    "Otra",
                    "Persona",
                    null,
                    null),
                CancellationToken.None);
            Assert.True(dupDni.IsFailure);

            var dupRfid = await createHandler.ExecuteAsync(
                new EmpleadoCreateCommand(
                    TipoDocumentoIdentidad.Dni,
                    "41239876",
                    "0012345678",
                    "Mateo",
                    "Quispe",
                    null,
                    null),
                CancellationToken.None);
            Assert.True(dupRfid.IsFailure);

            var updateHandler = new EmpleadoUpdateHandler(db, new FakeCurrentUserService("editor.rh"));
            var updateRes = await updateHandler.ExecuteAsync(
                new EmpleadoUpdateCommand(
                    res.Payload.Id,
                    new EmpleadoInput(
                        TipoDocumentoIdentidad.Dni,
                        "70894512",
                        "0012345679",
                        "Valeria",
                        "Torres",
                        "Jefa de Operaciones",
                        null)),
                CancellationToken.None);

            Assert.True(updateRes.IsSuccess);
            var stored = await db.Empleados.FirstAsync(x => x.Id == res.Payload.Id);
            Assert.Equal("0012345679", stored.CodigoRfid);
            Assert.Equal("editor.rh", stored.ModificadoPor);
        }
    }

    [Fact]
    public async Task RegistrarPorCodigo_FindsByDniOrRfid_PreventsImmediateDuplicate_AndListsRecent()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await OperacionesCampamentoSeeder.SeedAsync(db);
            await TerminalMarcacionSeeder.SeedAsync(db);

            db.Empleados.Add(new Empleado
            {
                TipoDocumento = TipoDocumentoIdentidad.Dni,
                NumeroDocumento = "70894512",
                CodigoRfid = "0001234567",
                Nombres = "Valeria",
                Apellidos = "Torres",
                Cargo = "Operaria",
                OperacionId = 1L,
                CreadoPor = "seed"
            });
            await db.SaveChangesAsync();

            var marcarHandler = new MarcarHandler(db, new FakeCurrentUserService("terminal.01"));

            // 1. Marcar por RFID (10 digitos)
            var resRfid = await marcarHandler.ExecuteAsync(
                new MarcarCommand("0001234567", TipoMarcacion.Entrada, null, null, 1L),
                CancellationToken.None);

            Assert.True(resRfid.IsSuccess);
            Assert.Equal(MetodoIdentificacion.Rfid, resRfid.Payload!.MetodoIdentificacion);
            Assert.Equal("70894512", resRfid.Payload.NumeroDocumento);
            Assert.False(resRfid.Payload.EsAlerta);

            // 2. Anti-rebote (<10s mismo tipo)
            var resDup = await marcarHandler.ExecuteAsync(
                new MarcarCommand("70894512", TipoMarcacion.Entrada, null, null, 1L),
                CancellationToken.None);
            Assert.True(resDup.IsFailure);

            // 3. Marcar Emergencia por DNI (8 digitos)
            var resEmergencia = await marcarHandler.ExecuteAsync(
                new MarcarCommand("70894512", TipoMarcacion.Emergencia, null, "Cita médica urgente", 1L),
                CancellationToken.None);
            Assert.True(resEmergencia.IsSuccess);
            Assert.Equal(MetodoIdentificacion.Documento, resEmergencia.Payload!.MetodoIdentificacion);
            Assert.True(resEmergencia.Payload.EsAlerta);

            // 4. Codigo desconocido
            var resUnknown = await marcarHandler.ExecuteAsync(
                new MarcarCommand("9999999999", TipoMarcacion.Salida, null, null, 1L),
                CancellationToken.None);
            Assert.True(resUnknown.IsFailure);

            // 5. Listar recientes
            var recientesHandler = new RecientesHandler(db);
            var recientes = await recientesHandler.ExecuteAsync(new RecientesQuery(1L, 10), CancellationToken.None);
            Assert.True(recientes.IsSuccess);
            Assert.Equal(2, recientes.Payload!.Items.Count);
            Assert.Equal(TipoMarcacion.Emergencia, recientes.Payload.Items.First().TipoMarcacion);

            // 6. Estado terminal
            var estadoHandler = new EstadoHandler(db);
            var estado = await estadoHandler.ExecuteAsync(new EstadoQuery(1L), CancellationToken.None);
            Assert.True(estado.IsSuccess);
            Assert.Equal("Sede Principal · Lima, PE", estado.Payload!.Ubicacion);
        }
    }

    [Fact]
    public async Task RegistrarPorCodigo_AllowsOnlyOneEntradaAndOneSalidaPerEmployeePerDay()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            await OperacionesCampamentoSeeder.SeedAsync(db);
            await TerminalMarcacionSeeder.SeedAsync(db);

            var empleado1 = new Empleado
            {
                TipoDocumento = TipoDocumentoIdentidad.Dni,
                NumeroDocumento = "70894512",
                CodigoRfid = "0001234567",
                Nombres = "Valeria",
                Apellidos = "Torres",
                Cargo = "Operaria",
                OperacionId = 1L,
                CreadoPor = "seed"
            };
            var empleado2 = new Empleado
            {
                TipoDocumento = TipoDocumentoIdentidad.Dni,
                NumeroDocumento = "41239876",
                CodigoRfid = "0007654321",
                Nombres = "Mateo",
                Apellidos = "Quispe",
                Cargo = "Operario",
                OperacionId = 1L,
                CreadoPor = "seed"
            };
            db.Empleados.AddRange(empleado1, empleado2);
            await db.SaveChangesAsync();

            var todayLima = SystemAcApi.Features.Asistencia.Shared.AsistenciaRules.GetLimaDate(DateTime.UtcNow);
            var yesterdayLima = todayLima.AddDays(-1);

            // Marcaciones previas de hace varias horas (fuera de ventana anti-rebote de 10s) y de ayer
            db.MarcacionesAsistencia.AddRange(
                new MarcacionAsistencia
                {
                    EmpleadoId = empleado1.Id,
                    TerminalId = 1L,
                    OperacionId = 1L,
                    TipoMarcacion = TipoMarcacion.Entrada,
                    MetodoIdentificacion = MetodoIdentificacion.Documento,
                    CodigoLeido = "70894512",
                    FechaHoraUtc = DateTime.UtcNow.AddDays(-1),
                    FechaJornada = yesterdayLima,
                    CreadoPor = "seed"
                },
                new MarcacionAsistencia
                {
                    EmpleadoId = empleado1.Id,
                    TerminalId = 1L,
                    OperacionId = 1L,
                    TipoMarcacion = TipoMarcacion.Entrada,
                    MetodoIdentificacion = MetodoIdentificacion.Documento,
                    CodigoLeido = "70894512",
                    FechaHoraUtc = DateTime.UtcNow.AddHours(-4),
                    FechaJornada = todayLima,
                    CreadoPor = "seed"
                },
                new MarcacionAsistencia
                {
                    EmpleadoId = empleado1.Id,
                    TerminalId = 1L,
                    OperacionId = 1L,
                    TipoMarcacion = TipoMarcacion.Emergencia,
                    MetodoIdentificacion = MetodoIdentificacion.Documento,
                    CodigoLeido = "70894512",
                    FechaHoraUtc = DateTime.UtcNow.AddHours(-2),
                    FechaJornada = todayLima,
                    EsAlerta = true,
                    CreadoPor = "seed"
                });
            await db.SaveChangesAsync();

            var marcarHandler = new MarcarHandler(db, new FakeCurrentUserService("terminal.01"));

            // Segunda Entrada hoy (incluso horas después) debe fallar
            var segundaEntrada = await marcarHandler.ExecuteAsync(
                new MarcarCommand("70894512", TipoMarcacion.Entrada, null, null, 1L),
                CancellationToken.None);
            Assert.True(segundaEntrada.IsFailure);
            Assert.Contains("Entrada", segundaEntrada.Message);

            // Primera Salida hoy debe permitirse
            var primeraSalida = await marcarHandler.ExecuteAsync(
                new MarcarCommand("70894512", TipoMarcacion.Salida, null, null, 1L),
                CancellationToken.None);
            Assert.True(primeraSalida.IsSuccess);

            // Simular que la Salida fue hace horas para confirmar que tampoco deja marcar doble Salida en el día
            var salidaEntity = await db.MarcacionesAsistencia.FirstAsync(x => x.Id == primeraSalida.Payload!.Id);
            salidaEntity.FechaHoraUtc = DateTime.UtcNow.AddHours(-1);
            await db.SaveChangesAsync();

            var segundaSalida = await marcarHandler.ExecuteAsync(
                new MarcarCommand("70894512", TipoMarcacion.Salida, null, null, 1L),
                CancellationToken.None);
            Assert.True(segundaSalida.IsFailure);
            Assert.Contains("Salida", segundaSalida.Message);

            // Emergencia fuera de los 10s sigue permitiéndose en el mismo día
            var segundaEmergencia = await marcarHandler.ExecuteAsync(
                new MarcarCommand("70894512", TipoMarcacion.Emergencia, null, "Nueva urgencia", 1L),
                CancellationToken.None);
            Assert.True(segundaEmergencia.IsSuccess);

            // Otro empleado sí puede marcar su Entrada hoy
            var entradaEmpleado2 = await marcarHandler.ExecuteAsync(
                new MarcarCommand("41239876", TipoMarcacion.Entrada, null, null, 1L),
                CancellationToken.None);
            Assert.True(entradaEmpleado2.IsSuccess);
            Assert.NotNull(entradaEmpleado2.Payload!.HoraEntradaComputadaUtc);
            Assert.Null(primeraSalida.Payload!.HoraEntradaComputadaUtc);
            Assert.Null(segundaEmergencia.Payload!.HoraEntradaComputadaUtc);
        }
    }

    [Fact]
    public void ComputeHoraEntradaUtc_AdjustsEntradaBefore0730Lima_AndKeepsLaterEntradaOrOtherTypes()
    {
        // 07:23:14 Lima (UTC-5) == 12:23:14 UTC
        var earlyEntradaUtc = new DateTime(2026, 12, 30, 12, 23, 14, DateTimeKind.Utc);
        var expected0730Utc = new DateTime(2026, 12, 30, 12, 30, 0, DateTimeKind.Utc);

        var computedEarly = SystemAcApi.Features.Asistencia.Shared.AsistenciaRules
            .ComputeHoraEntradaUtc(earlyEntradaUtc, TipoMarcacion.Entrada);
        Assert.Equal(expected0730Utc, computedEarly);

        // 07:45:10 Lima (UTC-5) == 12:45:10 UTC -> mantiene hora real
        var lateEntradaUtc = new DateTime(2026, 12, 30, 12, 45, 10, DateTimeKind.Utc);
        var computedLate = SystemAcApi.Features.Asistencia.Shared.AsistenciaRules
            .ComputeHoraEntradaUtc(lateEntradaUtc, TipoMarcacion.Entrada);
        Assert.Equal(lateEntradaUtc, computedLate);

        // Salida y Emergencia antes de las 7:30 -> null
        Assert.Null(SystemAcApi.Features.Asistencia.Shared.AsistenciaRules
            .ComputeHoraEntradaUtc(earlyEntradaUtc, TipoMarcacion.Salida));
        Assert.Null(SystemAcApi.Features.Asistencia.Shared.AsistenciaRules
            .ComputeHoraEntradaUtc(earlyEntradaUtc, TipoMarcacion.Emergencia));
    }
}
