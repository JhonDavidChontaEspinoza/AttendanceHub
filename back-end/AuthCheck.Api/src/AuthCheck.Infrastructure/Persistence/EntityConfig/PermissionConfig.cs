using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthCheck.Infrastructure.Persistence.EntityConfig;

public class PermissionConfig : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permission");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.KeyName).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Translations).HasColumnType("jsonb").IsRequired();
        builder.Property(p => p.ControlType).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Path).IsRequired().HasMaxLength(255);

        // Configuración de la relación jerárquica (padre-hijo)
        builder.HasOne(p => p.Parent)
              .WithMany(p => p.Children)
              .HasForeignKey(p => p.ParentId)
              .OnDelete(DeleteBehavior.Restrict); // Evita eliminar un padre si tiene hijos

        // Configuración de la relación con Tenant
        builder.HasOne(p => p.Tenant)
              .WithMany()
              .HasForeignKey(p => p.TenantId)
              .IsRequired()
              .OnDelete(DeleteBehavior.Restrict);
    }
}