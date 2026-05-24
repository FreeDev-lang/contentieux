using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class JudgmentConfiguration : IEntityTypeConfiguration<Judgment>
{
    public void Configure(EntityTypeBuilder<Judgment> builder)
    {
        builder.ToTable("judgments");

        builder.HasKey(e => e.JudgmentId);

        builder.HasIndex(e => e.CaseId)
            .IsUnique();

        builder.Property(e => e.JudgmentDate)
            .IsRequired();

        builder.Property(e => e.DecisionSummary)
            .IsRequired();

        builder.Property(e => e.Result)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(e => e.FinancialImpactType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(FinancialImpactType.Aucun);

        builder.Property(e => e.Amount)
            .HasDefaultValue(0m);

        builder.Property(e => e.IsContradictory)
            .HasDefaultValue(true);

        builder.Property(e => e.IsExecutable)
            .HasDefaultValue(false);

        builder.HasOne(e => e.Case)
            .WithOne(c => c.Judgment)
            .HasForeignKey<Judgment>(e => e.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Document)
            .WithMany()
            .HasForeignKey(e => e.DocumentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.CreatedByUser)
            .WithMany()
            .HasForeignKey(e => e.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
