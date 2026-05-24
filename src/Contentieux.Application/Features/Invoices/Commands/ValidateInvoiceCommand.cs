using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Invoices.Commands;

[RequirePermission("invoices.validate")]
public class ValidateInvoiceCommand : IRequest<Unit>
{
    public int InvoiceId { get; set; }
}
