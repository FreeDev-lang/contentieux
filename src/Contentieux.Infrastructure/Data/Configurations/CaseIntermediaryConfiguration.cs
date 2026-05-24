using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class CaseIntermediaryConfiguration : IEntityTypeConfiguration<CaseIntermediary>
{
    public void Configure(EntityTypeBuilder<CaseIntermediary> builder)
    {
        builder.ToTable("case_intermediaries");

        builder.HasKey(e => e.CaseIntermediaryId);

        builder.Property(e => e.RoleInCase)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.AssignedDate)
            .IsRequired();

        builder.HasOne(e => e.Case)
            .WithMany(c => c.CaseIntermediaries)
            .HasForeignKey(e => e.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Intermediary)
            .WithMany(i => i.CaseIntermediaries)
            .HasForeignKey(e => e.IntermediaryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
