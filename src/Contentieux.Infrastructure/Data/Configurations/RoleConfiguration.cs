using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");

        builder.HasKey(e => e.RoleId);

        builder.Property(e => e.RoleName)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.RoleName)
            .IsUnique();

        builder.Property(e => e.DisplayName)
            .IsRequired()
            .HasMaxLength(100);
    }
}
