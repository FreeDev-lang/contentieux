using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class CasePartyConfiguration : IEntityTypeConfiguration<CaseParty>
{
    public void Configure(EntityTypeBuilder<CaseParty> builder)
    {
        builder.ToTable("case_parties");

        builder.HasKey(e => e.CasePartyId);

        builder.Property(e => e.RoleInCase)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(e => new { e.CaseId, e.PartyId, e.RoleInCase })
            .IsUnique();

        builder.HasOne(e => e.Case)
            .WithMany(c => c.CaseParties)
            .HasForeignKey(e => e.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Party)
            .WithMany(p => p.CaseParties)
            .HasForeignKey(e => e.PartyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
