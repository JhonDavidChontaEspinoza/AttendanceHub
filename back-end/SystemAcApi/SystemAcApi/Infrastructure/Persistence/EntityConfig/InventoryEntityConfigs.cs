using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemAcApi.Domain.Entities;

namespace SystemAcApi.Infrastructure.Persistence.EntityConfig;

public sealed class RequisicionConfig : IEntityTypeConfiguration<Requisicion>
{
    public void Configure(EntityTypeBuilder<Requisicion> builder)
    {
        builder.ToTable("requisicion");
        builder.Property(x => x.Tipo).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.MotivoEspecial).HasMaxLength(400);
        builder.Property(x => x.AprobadoPor).HasMaxLength(100);
        builder.Property(x => x.DespachadoPor).HasMaxLength(100);
        builder.HasOne(x => x.Operacion).WithMany().HasForeignKey(x => x.OperacionId);
        builder.HasOne(x => x.Almacen).WithMany().HasForeignKey(x => x.AlmacenId);
    }
}

public sealed class RequisicionComidaConfig : IEntityTypeConfiguration<RequisicionComida>
{
    public void Configure(EntityTypeBuilder<RequisicionComida> builder)
    {
        builder.ToTable("requisicion_comida");
        builder.Property(x => x.PresupuestoRacion).HasColumnType("numeric(18,6)");
        builder.HasOne(x => x.Requisicion).WithMany(x => x.Comidas).HasForeignKey(x => x.RequisicionId);
        builder.HasOne(x => x.TipoComida).WithMany().HasForeignKey(x => x.TipoComidaId);
        builder.HasIndex(x => new { x.OperacionId, x.FechaProduccion, x.TipoComidaId, x.Anulada }).IsUnique();
    }
}

public sealed class RequisicionDetalleConfig : IEntityTypeConfiguration<RequisicionDetalle>
{
    public void Configure(EntityTypeBuilder<RequisicionDetalle> builder)
    {
        builder.ToTable("requisicion_detalle");
        builder.Property(x => x.CostoUnitario).HasColumnType("numeric(18,6)");
        builder.Property(x => x.CantidadDesayuno).HasColumnType("numeric(18,4)");
        builder.Property(x => x.CantidadAlmuerzo).HasColumnType("numeric(18,4)");
        builder.Property(x => x.CantidadCena).HasColumnType("numeric(18,4)");
        builder.Property(x => x.CantidadEspecial).HasColumnType("numeric(18,4)");
        builder.HasOne(x => x.Requisicion).WithMany(x => x.Detalles).HasForeignKey(x => x.RequisicionId);
        builder.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.ProductoId);
    }
}

public sealed class DespachoConfig : IEntityTypeConfiguration<Despacho>
{
    public void Configure(EntityTypeBuilder<Despacho> builder)
    {
        builder.ToTable("despacho");
        builder.HasIndex(x => x.RequisicionId).IsUnique();
        builder.HasOne(x => x.Requisicion).WithOne().HasForeignKey<Despacho>(x => x.RequisicionId);
        builder.HasOne(x => x.Movimiento).WithMany().HasForeignKey(x => x.MovimientoId);
    }
}

public sealed class MovimientoCabeceraConfig : IEntityTypeConfiguration<MovimientoCabecera>
{
    public void Configure(EntityTypeBuilder<MovimientoCabecera> builder)
    {
        builder.ToTable("movimiento_cabecera");
        builder.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.Documento).HasMaxLength(80).IsRequired();
        builder.HasOne(x => x.TipoMovimiento).WithMany().HasForeignKey(x => x.TipoMovimientoId);
        builder.HasOne(x => x.AlmacenOrigen).WithMany().HasForeignKey(x => x.AlmacenOrigenId);
        builder.HasOne(x => x.AlmacenDestino).WithMany().HasForeignKey(x => x.AlmacenDestinoId);
        builder.HasOne(x => x.Requisicion).WithMany().HasForeignKey(x => x.RequisicionId);
    }
}

public sealed class MovimientoDetalleConfig : IEntityTypeConfiguration<MovimientoDetalle>
{
    public void Configure(EntityTypeBuilder<MovimientoDetalle> builder)
    {
        builder.ToTable("movimiento_detalle");
        builder.Property(x => x.Cantidad).HasColumnType("numeric(18,4)");
        builder.Property(x => x.CostoUnitario).HasColumnType("numeric(18,6)");
        builder.Property(x => x.CostoTotal).HasColumnType("numeric(18,4)");
        builder.Property(x => x.SaldoResultante).HasColumnType("numeric(18,4)");
        builder.Property(x => x.CostoPromedioResultante).HasColumnType("numeric(18,6)");
        builder.HasOne(x => x.Movimiento).WithMany(x => x.Detalles).HasForeignKey(x => x.MovimientoId);
        builder.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.ProductoId);
    }
}

public sealed class SaldoProductoAlmacenConfig : IEntityTypeConfiguration<SaldoProductoAlmacen>
{
    public void Configure(EntityTypeBuilder<SaldoProductoAlmacen> builder)
    {
        builder.ToTable("saldo_producto_almacen");
        builder.HasIndex(x => new { x.ProductoId, x.AlmacenId }).IsUnique();
        builder.Property(x => x.Stock).HasColumnType("numeric(18,4)");
        builder.Property(x => x.CostoPromedio).HasColumnType("numeric(18,6)");
        builder.Property(x => x.Version)
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
        builder.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.ProductoId);
        builder.HasOne(x => x.Almacen).WithMany().HasForeignKey(x => x.AlmacenId);
    }
}

public sealed class CierrePeriodoConfig : IEntityTypeConfiguration<CierrePeriodo>
{
    public void Configure(EntityTypeBuilder<CierrePeriodo> builder)
    {
        builder.ToTable("cierre_periodo");
        builder.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.HasIndex(x => new { x.Anio, x.Mes }).IsUnique();
    }
}

public sealed class CierrePeriodoSaldoConfig : IEntityTypeConfiguration<CierrePeriodoSaldo>
{
    public void Configure(EntityTypeBuilder<CierrePeriodoSaldo> builder)
    {
        builder.ToTable("cierre_periodo_saldo");
        builder.Property(x => x.StockInicial).HasColumnType("numeric(18,4)");
        builder.Property(x => x.ValorInicial).HasColumnType("numeric(18,4)");
        builder.Property(x => x.StockFinal).HasColumnType("numeric(18,4)");
        builder.Property(x => x.ValorFinal).HasColumnType("numeric(18,4)");
        builder.HasOne(x => x.CierrePeriodo).WithMany(x => x.Saldos).HasForeignKey(x => x.CierreId);
        builder.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.ProductoId);
        builder.HasOne(x => x.Almacen).WithMany().HasForeignKey(x => x.AlmacenId);
    }
}
