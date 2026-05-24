namespace Contentieux.Application.Features.Invoices.Dtos;

public class CreateInvoiceRequest
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public int CaseId { get; set; }
    public int IntermediaryId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal AmountHt { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal AmountTtc { get; set; }
    public string InvoiceType { get; set; } = string.Empty;
    public string? Description { get; set; }
}
