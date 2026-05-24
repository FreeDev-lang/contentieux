using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications");

        builder.HasKey(e => e.NotificationId);

        builder.Property(e => e.NotificationType)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Message)
            .IsRequired();

        builder.Property(e => e.Severity)
            .HasConversion<string>()
            .HasMaxLength(15)
            .HasDefaultValue(NotificationSeverity.Info);

        builder.Property(e => e.IsRead)
            .HasDefaultValue(false);

        builder.HasIndex(e => new { e.UserId, e.IsRead });

        builder.HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Case)
            .WithMany()
            .HasForeignKey(e => e.CaseId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
