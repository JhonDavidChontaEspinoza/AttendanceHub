using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthCheck.Infrastructure.Persistence.EntityConfig;

public class ApplicationUserConfig : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasOne(u => u.Tenant)
              .WithMany(t => t.Users)
              .HasForeignKey(u => u.TenantId)
              .IsRequired()
              .OnDelete(DeleteBehavior.Restrict);

        // Reconfigurar el índice único para incluir TenantId en multitenant
        builder.HasIndex(u => new { u.NormalizedUserName, u.TenantId })
              .HasDatabaseName("UserNameIndex")
              .IsUnique();
    }
}
