using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Invoices.Commands;

[RequirePermission("invoices.pay")]
public class MarkInvoicePaidCommand : IRequest<Unit>
{
    public int InvoiceId { get; set; }
    public DateTime PaidAt { get; set; }
    public string PaymentReference { get; set; } = string.Empty;
}
