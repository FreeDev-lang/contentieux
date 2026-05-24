using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class DeadlineConfiguration : IEntityTypeConfiguration<Deadline>
{
    public void Configure(EntityTypeBuilder<Deadline> builder)
    {
        builder.ToTable("deadlines");

        builder.HasKey(e => e.DeadlineId);

        builder.Property(e => e.DeadlineType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(e => e.StartDate)
            .IsRequired();

        builder.Property(e => e.DurationDays)
            .IsRequired();

        builder.Property(e => e.EndDate)
            .IsRequired();

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(DeadlineStatus.Actif);

        builder.HasIndex(e => new { e.EndDate, e.Status });

        builder.HasOne(e => e.Case)
            .WithMany(c => c.Deadlines)
            .HasForeignKey(e => e.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Judgment)
            .WithMany(j => j.Deadlines)
            .HasForeignKey(e => e.JudgmentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
