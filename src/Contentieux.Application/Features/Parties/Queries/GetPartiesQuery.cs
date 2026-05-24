using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Parties.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Parties.Queries;

public class GetPartiesQuery : IRequest<PaginatedResponse<PartyDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
}
