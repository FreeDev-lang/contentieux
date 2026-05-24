using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");

        builder.HasKey(e => e.PermissionId);

        builder.Property(e => e.PermissionCode)
            .IsRequired()
            .HasMaxLength(80);

        builder.HasIndex(e => e.PermissionCode)
            .IsUnique();

        builder.Property(e => e.Module)
            .IsRequired()
            .HasMaxLength(50);
    }
}
