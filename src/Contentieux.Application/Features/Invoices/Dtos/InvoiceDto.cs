namespace Contentieux.Application.Features.Invoices.Dtos;

public class InvoiceDto
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int CaseId { get; set; }
    public string CaseReference { get; set; } = string.Empty;
    public int IntermediaryId { get; set; }
    public string IntermediaryName { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public decimal AmountHt { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal AmountTtc { get; set; }
    public string InvoiceType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ValidatedByName { get; set; }
    public DateTime? ValidatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? PaymentReference { get; set; }
    public int? DocumentId { get; set; }
    public string? RejectionReason { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
