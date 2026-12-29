using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SystemAcApi.Infrastructure.Persistence.EntityConfig;

public sealed class UnidadMedidaConfig : IEntityTypeConfiguration<UnidadMedida>
{
    public void Configure(EntityTypeBuilder<UnidadMedida> builder)
    {
        builder.ToTable("unidad_medida");
        builder.HasIndex(x => x.CodigoSunat).IsUnique();
        builder.Property(x => x.CodigoSunat).HasMaxLength(20).IsRequired();
        builder.Property(x => x.CodigoComercial).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
    }
}

public sealed class OperacionCampamentoConfig : IEntityTypeConfiguration<OperacionCampamento>
{
    public void Configure(EntityTypeBuilder<OperacionCampamento> builder)
    {
        builder.ToTable("operacion_campamento");
        builder.HasIndex(x => x.Codigo).IsUnique();
        builder.Property(x => x.Codigo).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
    }
}

public sealed class TipoComidaConfig : IEntityTypeConfiguration<TipoComida>
{
    public void Configure(EntityTypeBuilder<TipoComida> builder)
    {
        builder.ToTable("tipo_comida");
        builder.HasIndex(x => x.Codigo).IsUnique();
        builder.Property(x => x.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Nombre).HasMaxLength(80).IsRequired();
    }
}

public sealed class TipoMovimientoConfig : IEntityTypeConfiguration<TipoMovimiento>
{
    public void Configure(EntityTypeBuilder<TipoMovimiento> builder)
    {
        builder.ToTable("tipo_movimiento");
        builder.HasIndex(x => x.Codigo).IsUnique();
        builder.Property(x => x.Codigo).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Naturaleza).HasConversion<string>().HasMaxLength(10).IsRequired();
    }
}

public sealed class PresupuestoRacionConfig : IEntityTypeConfiguration<PresupuestoRacion>
{
    public void Configure(EntityTypeBuilder<PresupuestoRacion> builder)
    {
        builder.ToTable("presupuesto_racion");
        builder.Property(x => x.Monto).HasColumnType("numeric(18,6)");
        builder.HasOne(x => x.Operacion).WithMany().HasForeignKey(x => x.OperacionId);
        builder.HasOne(x => x.TipoComida).WithMany().HasForeignKey(x => x.TipoComidaId);
        builder.HasIndex(x => new { x.OperacionId, x.TipoComidaId, x.VigenteDesde });
    }
}

public sealed class AlmacenConfig : IEntityTypeConfiguration<Almacen>
{
    public void Configure(EntityTypeBuilder<Almacen> builder)
    {
        builder.ToTable("almacen");
        builder.HasIndex(x => x.CodigoSunat).IsUnique();
        builder.Property(x => x.Nombre).HasMaxLength(160).IsRequired();
        builder.Property(x => x.CodigoSunat).HasMaxLength(20).IsRequired();
    }
}

public sealed class CategoriaConfig : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("categoria");
        builder.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Descripcion).HasMaxLength(200);
    }
}

public sealed class ProductoConfig : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("producto");
        builder.HasIndex(x => x.Codigo).IsUnique();
        builder.Property(x => x.Codigo).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Nombre).HasMaxLength(200).IsRequired();
        builder.Property(x => x.PrecioReferencia).HasColumnType("numeric(18,6)");
        builder.HasOne(x => x.UnidadMedida).WithMany().HasForeignKey(x => x.UnidadMedidaId);
        builder.HasOne(x => x.Categoria).WithMany().HasForeignKey(x => x.CategoriaId);
    }
}
