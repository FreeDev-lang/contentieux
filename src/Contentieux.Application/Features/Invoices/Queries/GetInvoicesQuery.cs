using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Invoices.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Invoices.Queries;

public class GetInvoicesQuery : IRequest<PaginatedResponse<InvoiceDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Status { get; set; }
    public int? IntermediaryId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? DirectionId { get; set; }
}
