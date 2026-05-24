using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class IntermediaryConfiguration : IEntityTypeConfiguration<Intermediary>
{
    public void Configure(EntityTypeBuilder<Intermediary> builder)
    {
        builder.ToTable("intermediaries");

        builder.HasKey(e => e.IntermediaryId);

        builder.Property(e => e.IntermediaryType)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.LicenseNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(e => e.LicenseNumber)
            .IsUnique();

        builder.Property(e => e.IsActive)
            .HasDefaultValue(true);
    }
}
