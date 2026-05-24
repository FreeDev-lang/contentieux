using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class PartyConfiguration : IEntityTypeConfiguration<Party>
{
    public void Configure(EntityTypeBuilder<Party> builder)
    {
        builder.ToTable("parties");

        builder.HasKey(e => e.PartyId);

        builder.Property(e => e.PartyType)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.Nin)
            .HasMaxLength(18);

        builder.HasIndex(e => e.Nin)
            .IsUnique()
            .HasFilter("\"Nin\" IS NOT NULL");

        builder.HasIndex(p => p.FullName).HasDatabaseName("idx_parties_name");

        builder.Property(e => e.RcNumber)
            .HasMaxLength(30);
    }
}
