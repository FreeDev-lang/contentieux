using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Cases.Dtos;
using Contentieux.Application.Features.Cases.Queries;
using MediatR;

namespace Contentieux.Application.Features.Cases.Queries;

public class GetCasesQuery : IRequest<PaginatedResponse<CaseListDto>>, ICaseFilterParameters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Status { get; set; }
    public int? CategoryId { get; set; }
    public int? CourtId { get; set; }
    public int? Year { get; set; }
    public string? Search { get; set; }
    public int? IntermediaryId { get; set; }
    public int? DirectionId { get; set; }
}
