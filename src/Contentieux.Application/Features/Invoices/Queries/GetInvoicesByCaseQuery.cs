using Contentieux.Application.Features.Invoices.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Invoices.Queries;

public class GetInvoicesByCaseQuery : IRequest<List<InvoiceDto>>
{
    public int CaseId { get; set; }
}
