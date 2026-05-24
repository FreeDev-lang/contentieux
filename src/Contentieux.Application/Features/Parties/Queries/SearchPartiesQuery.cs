using Contentieux.Application.Features.Parties.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Parties.Queries;

public class SearchPartiesQuery : IRequest<List<PartyDto>>
{
    public string Search { get; set; } = string.Empty;
}
