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
}
