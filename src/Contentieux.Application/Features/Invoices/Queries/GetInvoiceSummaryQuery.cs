using Contentieux.Application.Features.Invoices.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Invoices.Queries;

public class GetInvoiceSummaryQuery : IRequest<InvoiceSummaryDto>
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? DirectionId { get; set; }
}
