using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class CaseConfiguration : IEntityTypeConfiguration<Case>
{
    public void Configure(EntityTypeBuilder<Case> builder)
    {
        builder.ToTable("cases");

        builder.HasKey(e => e.CaseId);

        builder.Property(e => e.ReferenceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(CaseStatus.Ouverte);

        builder.Property(e => e.CaseNature)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(e => e.FilingDate)
            .IsRequired();

        builder.Property(c => c.FilingYear)
            .HasComputedColumnSql("EXTRACT(YEAR FROM \"FilingDate\")::int", stored: true);

        builder.Property(e => e.OurRole)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(c => new { c.ReferenceNumber, c.CourtId, c.FilingYear })
            .IsUnique()
            .HasDatabaseName("ix_cases_reference_court_year");

        builder.HasIndex(c => c.Status).HasDatabaseName("idx_cases_status");
        builder.HasIndex(c => c.FilingDate).IsDescending().HasDatabaseName("idx_cases_filing_date");
        builder.HasIndex(c => c.DirectionId).HasDatabaseName("idx_cases_direction");
        builder.HasIndex(c => c.AssignedTo).HasDatabaseName("idx_cases_assigned");

        builder.HasOne(e => e.ParentCase)
            .WithMany(c => c.ChildCases)
            .HasForeignKey(e => e.ParentCaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Direction)
            .WithMany(d => d.Cases)
            .HasForeignKey(e => e.DirectionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Category)
            .WithMany(c => c.Cases)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Court)
            .WithMany(c => c.Cases)
            .HasForeignKey(e => e.CourtId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.CreatedByUser)
            .WithMany()
            .HasForeignKey(e => e.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.AssignedToUser)
            .WithMany()
            .HasForeignKey(e => e.AssignedTo)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
