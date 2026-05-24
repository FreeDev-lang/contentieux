using Contentieux.Application.Features.Parties.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Parties.Queries;

public class GetPartyByIdQuery : IRequest<PartyDto>
{
    public int PartyId { get; set; }
}
