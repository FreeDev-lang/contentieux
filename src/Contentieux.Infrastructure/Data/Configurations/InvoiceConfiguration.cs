using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contentieux.Infrastructure.Data.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("invoices");

        builder.HasKey(e => e.InvoiceId);

        builder.Property(e => e.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.InvoiceDate)
            .IsRequired();

        builder.Property(e => e.AmountHt)
            .IsRequired();

        builder.Property(e => e.AmountTtc)
            .IsRequired();

        builder.Property(e => e.InvoiceType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(InvoiceStatus.Soumise);

        builder.HasIndex(e => e.Status);

        builder.HasIndex(i => i.InvoiceNumber).IsUnique().HasDatabaseName("uq_invoices_number");

        builder.HasOne(e => e.Case)
            .WithMany(c => c.Invoices)
            .HasForeignKey(e => e.CaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Intermediary)
            .WithMany(i => i.Invoices)
            .HasForeignKey(e => e.IntermediaryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ValidatedByUser)
            .WithMany()
            .HasForeignKey(e => e.ValidatedBy)
            .OnDelete(DeleteBehavior.SetNull);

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
