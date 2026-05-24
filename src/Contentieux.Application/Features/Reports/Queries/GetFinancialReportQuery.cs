using Contentieux.Application.Common.Attributes;
using Contentieux.Application.Features.Reports.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Reports.Queries;

[RequirePermission("reports.read")]
public class GetFinancialReportQuery : IRequest<FinancialReportDto>
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? DirectionId { get; set; }
}
