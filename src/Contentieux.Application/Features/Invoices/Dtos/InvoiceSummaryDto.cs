namespace Contentieux.Application.Features.Invoices.Dtos;

public class InvoiceSummaryDto
{
    public int TotalCount { get; set; }
    public decimal TotalAmountTtc { get; set; }
    public int PendingCount { get; set; }
    public decimal PendingAmount { get; set; }
    public int PaidCount { get; set; }
    public decimal PaidAmount { get; set; }
}
