namespace Contentieux.Application.Features.Intermediaries.Dtos;

public class IntermediaryCaseBriefDto
{
    public int CaseId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string RoleInCase { get; set; } = string.Empty;
}

public class IntermediaryInvoiceSummaryDto
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public decimal AmountTtc { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class IntermediaryDetailDto : IntermediaryDto
{
    public List<IntermediaryCaseBriefDto> Cases { get; set; } = new();
    public List<IntermediaryInvoiceSummaryDto> Invoices { get; set; } = new();
}
