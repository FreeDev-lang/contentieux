using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class HearingConfiguration : IEntityTypeConfiguration<Hearing>
{
    public void Configure(EntityTypeBuilder<Hearing> builder)
    {
        builder.ToTable("hearings");

        builder.HasKey(e => e.HearingId);

        builder.Property(e => e.HearingDate)
            .IsRequired();

        builder.Property(e => e.HearingType)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(e => e.Outcome)
            .HasConversion<string>()
            .HasMaxLength(40);

        builder.HasIndex(e => e.HearingDate);

        builder.HasIndex(e => new { e.CaseId, e.HearingDate });

        builder.HasOne(e => e.Case)
            .WithMany(c => c.Hearings)
            .HasForeignKey(e => e.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.NextHearing)
            .WithMany()
            .HasForeignKey(e => e.NextHearingId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.CreatedByUser)
            .WithMany()
            .HasForeignKey(e => e.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
