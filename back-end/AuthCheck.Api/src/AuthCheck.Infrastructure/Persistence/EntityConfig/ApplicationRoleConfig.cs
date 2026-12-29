using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthCheck.Infrastructure.Persistence.EntityConfig;

public class ApplicationRoleConfig : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        builder.Property(r => r.KeyName).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Translations).HasColumnType("jsonb").IsRequired();

        builder.HasOne(r => r.Tenant)
              .WithMany()
              .HasForeignKey(r => r.TenantId)
              .IsRequired()
              .OnDelete(DeleteBehavior.Restrict);

        // Reconfigurar el índice único para incluir TenantId en multitenant
        builder.HasIndex(r => new { r.NormalizedName, r.TenantId })
              .HasDatabaseName("RoleNameIndex")
              .IsUnique();
    }
}
