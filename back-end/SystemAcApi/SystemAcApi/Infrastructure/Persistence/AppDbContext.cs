using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain;
using SystemAcApi.Domain.Entities;

namespace SystemAcApi.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UnidadMedida> UnidadesMedida => Set<UnidadMedida>();
    public DbSet<OperacionCampamento> OperacionesCampamento => Set<OperacionCampamento>();
    public DbSet<TipoComida> TiposComida => Set<TipoComida>();
    public DbSet<TipoMovimiento> TiposMovimiento => Set<TipoMovimiento>();
    public DbSet<PresupuestoRacion> PresupuestosRacion => Set<PresupuestoRacion>();
    public DbSet<Almacen> Almacenes => Set<Almacen>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Requisicion> Requisiciones => Set<Requisicion>();
    public DbSet<RequisicionComida> RequisicionesComida => Set<RequisicionComida>();
    public DbSet<RequisicionDetalle> RequisicionesDetalle => Set<RequisicionDetalle>();
    public DbSet<Despacho> Despachos => Set<Despacho>();
    public DbSet<MovimientoCabecera> MovimientosCabecera => Set<MovimientoCabecera>();
    public DbSet<MovimientoDetalle> MovimientosDetalle => Set<MovimientoDetalle>();
    public DbSet<SaldoProductoAlmacen> SaldosProductoAlmacen => Set<SaldoProductoAlmacen>();
    public DbSet<CierrePeriodo> CierresPeriodo => Set<CierrePeriodo>();
    public DbSet<CierrePeriodoSaldo> CierresPeriodoSaldo => Set<CierrePeriodoSaldo>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<TerminalMarcacion> TerminalesMarcacion => Set<TerminalMarcacion>();
    public DbSet<MarcacionAsistencia> MarcacionesAsistencia => Set<MarcacionAsistencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("system_ac");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.ConfigureAudit();
        if (Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true)
        {
            modelBuilder.Entity<SaldoProductoAlmacen>().Property(x => x.Version).HasDefaultValue(1u);
        }
        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditValues();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditValues();
        return base.SaveChanges();
    }

    private void ApplyAuditValues()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<AuditEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreadoEn == default)
                {
                    entry.Entity.CreadoEn = now;
                }

                if (string.IsNullOrWhiteSpace(entry.Entity.CreadoPor))
                {
                    entry.Entity.CreadoPor = "system";
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModificadoEn = now;
                if (string.IsNullOrWhiteSpace(entry.Entity.ModificadoPor))
                {
                    entry.Entity.ModificadoPor = "system";
                }
            }
        }
    }
}
