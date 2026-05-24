using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Invoices.Commands;

[RequirePermission("invoices.create")]
public class CreateInvoiceCommand : IRequest<int>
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
    public Stream? FileStream { get; set; }
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public long? FileSize { get; set; }
}
