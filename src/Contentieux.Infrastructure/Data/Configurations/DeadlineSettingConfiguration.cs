using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class DeadlineSettingConfiguration : IEntityTypeConfiguration<DeadlineSetting>
{
    public void Configure(EntityTypeBuilder<DeadlineSetting> builder)
    {
        builder.ToTable("deadline_settings");

        builder.HasKey(e => e.SettingId);

        builder.Property(e => e.DeadlineType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(e => e.DeadlineType)
            .IsUnique();

        builder.Property(e => e.DurationDays)
            .IsRequired();

        builder.Property(e => e.AlertDaysBefore)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasOne(e => e.UpdatedByUser)
            .WithMany()
            .HasForeignKey(e => e.UpdatedBy)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
