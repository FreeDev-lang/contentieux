using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Invoice : BaseEntity
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int CaseId { get; set; }
    public int IntermediaryId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal AmountHt { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal AmountTtc { get; set; }
    public InvoiceType InvoiceType { get; set; }
    public string? Description { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Soumise;
    public int? ValidatedBy { get; set; }
    public DateTime? ValidatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? PaymentReference { get; set; }
    public int? DocumentId { get; set; }
    public string? RejectionReason { get; set; }
    public int CreatedBy { get; set; }

    public Case Case { get; set; } = null!;
    public Intermediary Intermediary { get; set; } = null!;
    public User? ValidatedByUser { get; set; }
    public Document? Document { get; set; }
    public User CreatedByUser { get; set; } = null!;
}
