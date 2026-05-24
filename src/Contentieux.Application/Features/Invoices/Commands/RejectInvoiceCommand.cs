using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Invoices.Commands;

[RequirePermission("invoices.validate")]
public class RejectInvoiceCommand : IRequest<Unit>
{
    public int InvoiceId { get; set; }
    public string RejectionReason { get; set; } = string.Empty;
}
