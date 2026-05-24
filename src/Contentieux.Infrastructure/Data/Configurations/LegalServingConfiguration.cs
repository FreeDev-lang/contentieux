using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class LegalServingConfiguration : IEntityTypeConfiguration<LegalServing>
{
    public void Configure(EntityTypeBuilder<LegalServing> builder)
    {
        builder.ToTable("legal_servings");

        builder.HasKey(e => e.ServingId);

        builder.Property(e => e.ServingType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(e => e.ServingDate)
            .IsRequired();

        builder.Property(e => e.ServedTo)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.ServedDocument)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.IsSuccessful)
            .HasDefaultValue(true);

        builder.Property(e => e.TriggersDeadline)
            .HasDefaultValue(false);

        builder.HasOne(e => e.Case)
            .WithMany(c => c.LegalServings)
            .HasForeignKey(e => e.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Intermediary)
            .WithMany()
            .HasForeignKey(e => e.IntermediaryId)
            .OnDelete(DeleteBehavior.Restrict);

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
