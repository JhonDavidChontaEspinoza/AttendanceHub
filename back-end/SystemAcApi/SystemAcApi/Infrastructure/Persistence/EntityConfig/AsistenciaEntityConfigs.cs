using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemAcApi.Domain.Entities;

namespace SystemAcApi.Infrastructure.Persistence.EntityConfig;

public sealed class EmpleadoConfig : IEntityTypeConfiguration<Empleado>
{
    public void Configure(EntityTypeBuilder<Empleado> builder)
    {
        builder.ToTable("empleado");
        builder.Property(x => x.TipoDocumento).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.NumeroDocumento).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.NumeroDocumento).IsUnique();
        builder.Property(x => x.CodigoRfid).HasMaxLength(64);
        builder.HasIndex(x => x.CodigoRfid).IsUnique().HasFilter("\"CodigoRfid\" IS NOT NULL");
        builder.Property(x => x.Nombres).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Apellidos).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Cargo).HasMaxLength(100);
        builder.HasOne(x => x.Operacion)
            .WithMany()
            .HasForeignKey(x => x.OperacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class TerminalMarcacionConfig : IEntityTypeConfiguration<TerminalMarcacion>
{
    public void Configure(EntityTypeBuilder<TerminalMarcacion> builder)
    {
        builder.ToTable("terminal_marcacion");
        builder.HasIndex(x => x.Codigo).IsUnique();
        builder.Property(x => x.Codigo).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Ubicacion).HasMaxLength(160).IsRequired();
        builder.HasOne(x => x.Operacion)
            .WithMany()
            .HasForeignKey(x => x.OperacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class MarcacionAsistenciaConfig : IEntityTypeConfiguration<MarcacionAsistencia>
{
    public void Configure(EntityTypeBuilder<MarcacionAsistencia> builder)
    {
        builder.ToTable("marcacion_asistencia");
        builder.Property(x => x.TipoMarcacion).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.MetodoIdentificacion).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.CodigoLeido).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Notas).HasMaxLength(500);
        builder.HasOne(x => x.Empleado)
            .WithMany()
            .HasForeignKey(x => x.EmpleadoId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Terminal)
            .WithMany()
            .HasForeignKey(x => x.TerminalId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Operacion)
            .WithMany()
            .HasForeignKey(x => x.OperacionId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.EmpleadoId, x.FechaJornada });
        builder.HasIndex(x => x.FechaHoraUtc);
    }
}
