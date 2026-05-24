using Contentieux.Application.Common.Attributes;
using Contentieux.Application.Features.Cases.Queries;
using MediatR;

namespace Contentieux.Application.Features.Cases.Queries;

[RequirePermission("reports.export")]
public class ExportCasesQuery : IRequest<byte[]>, ICaseFilterParameters
{
    public string? Status { get; set; }
    public int? CategoryId { get; set; }
    public int? CourtId { get; set; }
    public int? Year { get; set; }
    public string? Search { get; set; }
    public int? IntermediaryId { get; set; }
    public int? DirectionId { get; set; }
}
