using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Domain.Entities;
using SystemAcApi.Domain.Enums;
using SystemAcApi.Infrastructure.Persistence;
using Xunit;

// Aliases for Operaciones
using OperacionCreateHandler = SystemAcApi.Features.Operaciones.Create.Handler;
using OperacionCreateCommand = SystemAcApi.Features.Operaciones.Create.Command;
using OperacionUpdateHandler = SystemAcApi.Features.Operaciones.Update.Handler;
using OperacionUpdateCommand = SystemAcApi.Features.Operaciones.Update.Command;
using OperacionInput = SystemAcApi.Features.Operaciones.Update.OperacionInput;

// Aliases for UnidadesMedida
using UmCreateHandler = SystemAcApi.Features.UnidadesMedida.Create.Handler;
using UmCreateCommand = SystemAcApi.Features.UnidadesMedida.Create.Command;
using UmUpdateHandler = SystemAcApi.Features.UnidadesMedida.Update.Handler;
using UmUpdateCommand = SystemAcApi.Features.UnidadesMedida.Update.Command;
using UmInput = SystemAcApi.Features.UnidadesMedida.Update.UnidadMedidaInput;

// Aliases for PresupuestosRacion
using PresupuestoCreateHandler = SystemAcApi.Features.PresupuestosRacion.Create.Handler;
using PresupuestoCreateCommand = SystemAcApi.Features.PresupuestosRacion.Create.Command;
using PresupuestoUpdateHandler = SystemAcApi.Features.PresupuestosRacion.Update.Handler;
using PresupuestoUpdateCommand = SystemAcApi.Features.PresupuestosRacion.Update.Command;
using PresupuestoInput = SystemAcApi.Features.PresupuestosRacion.Update.PresupuestoInput;

// Aliases for Requisiciones
using ReqCreateHandler = SystemAcApi.Features.Requisiciones.Create.Handler;
using ReqCreateCommand = SystemAcApi.Features.Requisiciones.Create.Command;
using ReqUpdateHandler = SystemAcApi.Features.Requisiciones.Update.Handler;
using ReqUpdateCommand = SystemAcApi.Features.Requisiciones.Update.Command;
using ReqUpdateInput = SystemAcApi.Features.Requisiciones.Update.RequisicionUpdateInput;
using ReqAprobarHandler = SystemAcApi.Features.Requisiciones.Aprobar.Handler;
using ReqAprobarCommand = SystemAcApi.Features.Requisiciones.Aprobar.Command;
using ReqCancelHandler = SystemAcApi.Features.Requisiciones.Cancel.Handler;
using ReqCancelCommand = SystemAcApi.Features.Requisiciones.Cancel.Command;

// Aliases for Kardex
using CerrarPeriodoHandler = SystemAcApi.Features.Kardex.CerrarPeriodo.Handler;
using CerrarPeriodoCommand = SystemAcApi.Features.Kardex.CerrarPeriodo.Command;

namespace SystemAc.UnitTests;

public class FeaturesAuditTests
{
    private sealed class FakeCurrentUserService(string? userName, long? userId = null, long? tenantId = null) : ICurrentUserService
    {
        public string? UserName => userName;
        public long? UserId => userId;
        public long? TenantId => tenantId;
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
    public async Task Operaciones_CreateAndUpdate_PropagatesAuditUser()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var createHandler = new OperacionCreateHandler(db, new FakeCurrentUserService("juan.perez"));
            var createRes = await createHandler.ExecuteAsync(new OperacionCreateCommand("OP-01", "Campamento Central"), CancellationToken.None);
            Assert.True(createRes.IsSuccess);

            var created = await db.OperacionesCampamento.FirstOrDefaultAsync(x => x.Id == createRes.Payload!.Id);
            Assert.NotNull(created);
            Assert.Equal("juan.perez", created.CreadoPor);

            var updateHandler = new OperacionUpdateHandler(db, new FakeCurrentUserService("maria.editor"));
            var updateRes = await updateHandler.ExecuteAsync(
                new OperacionUpdateCommand(created.Id, new OperacionInput("OP-01", "Campamento Central Modificado")),
                CancellationToken.None);
            Assert.True(updateRes.IsSuccess);

            var updated = await db.OperacionesCampamento.FirstOrDefaultAsync(x => x.Id == created.Id);
            Assert.NotNull(updated);
            Assert.Equal("juan.perez", updated.CreadoPor);
            Assert.Equal("maria.editor", updated.ModificadoPor);
            Assert.NotNull(updated.ModificadoEn);
        }
    }

    [Fact]
    public async Task UnidadesMedida_CreateAndUpdate_PropagatesAuditUser()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var createHandler = new UmCreateHandler(db, new FakeCurrentUserService("pedro.almacen"));
            var createRes = await createHandler.ExecuteAsync(new UmCreateCommand("NIU", "UND", "Unidad"), CancellationToken.None);
            Assert.True(createRes.IsSuccess);

            var created = await db.UnidadesMedida.FirstOrDefaultAsync(x => x.Id == createRes.Payload!.Id);
            Assert.NotNull(created);
            Assert.Equal("pedro.almacen", created.CreadoPor);

            var updateHandler = new UmUpdateHandler(db, new FakeCurrentUserService("luis.supervisor"));
            var updateRes = await updateHandler.ExecuteAsync(
                new UmUpdateCommand(created.Id, new UmInput("NIU", "UND", "Unidad Actualizada")),
                CancellationToken.None);
            Assert.True(updateRes.IsSuccess);

            var updated = await db.UnidadesMedida.FirstOrDefaultAsync(x => x.Id == created.Id);
            Assert.NotNull(updated);
            Assert.Equal("pedro.almacen", updated.CreadoPor);
            Assert.Equal("luis.supervisor", updated.ModificadoPor);
            Assert.NotNull(updated.ModificadoEn);
        }
    }

    [Fact]
    public async Task Requisiciones_CreateUpdateAprobarCancel_PropagatesAuditUser()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var op = new OperacionCampamento { Codigo = "OP-REQ", Nombre = "Planta", CreadoPor = "setup" };
            var almacen = new Almacen { CodigoSunat = "001", Nombre = "Almacén Central", CreadoPor = "setup" };
            db.OperacionesCampamento.Add(op);
            db.Almacenes.Add(almacen);
            await db.SaveChangesAsync();

            // 1. Create (Especial)
            var createHandler = new ReqCreateHandler(db, new FakeCurrentUserService("chef.mario"));
            var createRes = await createHandler.ExecuteAsync(new ReqCreateCommand(
                TipoRequisicion.Especial,
                op.Id,
                DateOnly.FromDateTime(DateTime.UtcNow),
                DateOnly.FromDateTime(DateTime.UtcNow),
                almacen.Id,
                "Evento fin de año",
                [],
                []), CancellationToken.None);

            Assert.True(createRes.IsSuccess);
            var req = await db.Requisiciones.FirstOrDefaultAsync(x => x.Id == createRes.Payload!.Id);
            Assert.NotNull(req);
            Assert.Equal("chef.mario", req.CreadoPor);
            Assert.Null(req.AprobadoPor);
            Assert.Null(req.DespachadoPor);

            // 2. Update
            var updateHandler = new ReqUpdateHandler(db, new FakeCurrentUserService("asistente.pedro"));
            var updateRes = await updateHandler.ExecuteAsync(new ReqUpdateCommand(
                req.Id,
                new ReqUpdateInput(
                    TipoRequisicion.Especial,
                    op.Id,
                    DateOnly.FromDateTime(DateTime.UtcNow),
                    DateOnly.FromDateTime(DateTime.UtcNow),
                    almacen.Id,
                    "Evento fin de año - Actualizado",
                    [],
                    [])), CancellationToken.None);

            Assert.True(updateRes.IsSuccess);
            var reqUpdated = await db.Requisiciones.FirstOrDefaultAsync(x => x.Id == req.Id);
            Assert.NotNull(reqUpdated);
            Assert.Equal("chef.mario", reqUpdated.CreadoPor);
            Assert.Equal("asistente.pedro", reqUpdated.ModificadoPor);

            // 3. Aprobar
            var aprobarHandler = new ReqAprobarHandler(db, new FakeCurrentUserService("jefe.aprobador"));
            var aprobarRes = await aprobarHandler.ExecuteAsync(new ReqAprobarCommand(req.Id), CancellationToken.None);
            Assert.True(aprobarRes.IsSuccess);
            var reqAprobado = await db.Requisiciones.FirstOrDefaultAsync(x => x.Id == req.Id);
            Assert.NotNull(reqAprobado);
            Assert.Equal("jefe.aprobador", reqAprobado.ModificadoPor);
            Assert.Equal("jefe.aprobador", reqAprobado.AprobadoPor);
            Assert.Equal(EstadoRequisicion.Aprobada, reqAprobado.Estado);

            // 4. Cancel
            var cancelHandler = new ReqCancelHandler(db, new FakeCurrentUserService("auditor.cancelador"));
            var cancelRes = await cancelHandler.ExecuteAsync(new ReqCancelCommand(req.Id), CancellationToken.None);
            Assert.True(cancelRes.IsSuccess);
            var reqCancelado = await db.Requisiciones.FirstOrDefaultAsync(x => x.Id == req.Id);
            Assert.NotNull(reqCancelado);
            Assert.Equal("auditor.cancelador", reqCancelado.ModificadoPor);
            Assert.Equal(EstadoRequisicion.Anulada, reqCancelado.Estado);
        }
    }

    [Fact]
    public async Task CerrarPeriodo_PropagatesAuditUser()
    {
        var (db, conn) = CreateContext();
        using (conn)
        using (db)
        {
            var handler = new CerrarPeriodoHandler(db, new FakeCurrentUserService("contador.general"));
            var response = await handler.ExecuteAsync(new CerrarPeriodoCommand(2026, 11), CancellationToken.None);

            Assert.True(response.IsSuccess);
            var cierre = await db.CierresPeriodo.FirstOrDefaultAsync(x => x.Anio == 2026 && x.Mes == 11);
            Assert.NotNull(cierre);
            Assert.Equal("contador.general", cierre.CerradoPor);
            Assert.Equal("contador.general", cierre.CreadoPor);
            Assert.Equal("contador.general", cierre.ModificadoPor);
        }
    }
}
