using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Intermediaries.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Intermediaries.Queries;

public class GetIntermediariesQuery : IRequest<PaginatedResponse<IntermediaryDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Type { get; set; }
    public string? Search { get; set; }
}
