using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain;

namespace SystemAcApi.Infrastructure.Persistence;

public static class ModelBuilderAuditExtensions
{
    public static ModelBuilder ConfigureAudit(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(AuditEntity).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType, b =>
                {
                    b.Property(nameof(AuditEntity.CreadoEn))
                        .IsRequired();

                    b.Property(nameof(AuditEntity.CreadoPor))
                        .HasMaxLength(100)
                        .IsRequired();

                    b.Property(nameof(AuditEntity.ModificadoEn));

                    b.Property(nameof(AuditEntity.ModificadoPor))
                        .HasMaxLength(100);

                    b.Property(nameof(AuditEntity.Activo))
                        .IsRequired()
                        .HasDefaultValue(true);
                });
            }
        }

        return modelBuilder;
    }
}
