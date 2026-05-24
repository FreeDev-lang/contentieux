using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class DirectionConfiguration : IEntityTypeConfiguration<Direction>
{
    public void Configure(EntityTypeBuilder<Direction> builder)
    {
        builder.ToTable("directions");

        builder.HasKey(e => e.DirectionId);

        builder.Property(e => e.DirectionName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.DirectionCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasIndex(e => e.DirectionCode)
            .IsUnique();

        builder.Property(e => e.Wilaya)
            .HasMaxLength(100);

        builder.Property(e => e.IsCentral)
            .HasDefaultValue(false);

        builder.Property(e => e.IsActive)
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedAt)
            .HasDefaultValueSql("NOW()");
    }
}
