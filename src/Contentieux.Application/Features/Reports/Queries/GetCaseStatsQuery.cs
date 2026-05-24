using Contentieux.Application.Common.Attributes;
using Contentieux.Application.Features.Reports.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Reports.Queries;

[RequirePermission("reports.read")]
public class GetCaseStatsQuery : IRequest<CaseStatsDto>
{
    public int? Year { get; set; }
    public int? DirectionId { get; set; }
}
