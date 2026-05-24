using Contentieux.Application.Features.Search.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Search.Queries;

public class GetGlobalSearchQuery : IRequest<GlobalSearchResultDto>
{
    public string Q { get; set; } = string.Empty;
}
