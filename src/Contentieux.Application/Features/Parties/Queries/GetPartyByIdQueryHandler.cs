using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Parties.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Parties.Queries;

public class GetPartyByIdQueryHandler : IRequestHandler<GetPartyByIdQuery, PartyDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPartyByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PartyDto> Handle(GetPartyByIdQuery request, CancellationToken cancellationToken)
    {
        var party = await _unitOfWork.Repository<Party>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PartyId == request.PartyId, cancellationToken);

        if (party is null)
        {
            throw new NotFoundException(nameof(Party), request.PartyId);
        }

        var caseCount = await _unitOfWork.Repository<CaseParty>()
            .Query()
            .AsNoTracking()
            .CountAsync(cp => cp.PartyId == request.PartyId, cancellationToken);

        return PartyMapper.ToDto(party, caseCount);
    }
}
