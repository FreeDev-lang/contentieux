using Contentieux.Application.Features.Parties.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Parties.Queries;

public class SearchPartiesQueryHandler : IRequestHandler<SearchPartiesQuery, List<PartyDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchPartiesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<PartyDto>> Handle(SearchPartiesQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Party>()
            .Query()
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(p =>
                p.FullName.Contains(request.Search) ||
                (p.Nin != null && p.Nin.Contains(request.Search)));
        }

        var parties = await query
            .OrderBy(p => p.FullName)
            .Take(10)
            .ToListAsync(cancellationToken);

        var partyIds = parties.Select(p => p.PartyId).ToList();

        var caseCounts = await _unitOfWork.Repository<CaseParty>()
            .Query()
            .AsNoTracking()
            .Where(cp => partyIds.Contains(cp.PartyId))
            .GroupBy(cp => cp.PartyId)
            .Select(g => new { PartyId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PartyId, x => x.Count, cancellationToken);

        return parties
            .Select(p => PartyMapper.ToDto(p, caseCounts.GetValueOrDefault(p.PartyId)))
            .ToList();
    }
}
