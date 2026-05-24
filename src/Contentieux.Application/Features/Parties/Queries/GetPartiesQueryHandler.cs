using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Parties.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Parties.Queries;

public class GetPartiesQueryHandler : IRequestHandler<GetPartiesQuery, PaginatedResponse<PartyDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPartiesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedResponse<PartyDto>> Handle(GetPartiesQuery request, CancellationToken cancellationToken)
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

        var orderedQuery = query.OrderBy(p => p.FullName);

        var paginatedList = await PaginatedList<Party>.CreateAsync(
            orderedQuery,
            request.Page,
            request.PageSize,
            cancellationToken);

        var partyIds = paginatedList.Items.Select(p => p.PartyId).ToList();

        var caseCounts = await _unitOfWork.Repository<CaseParty>()
            .Query()
            .AsNoTracking()
            .Where(cp => partyIds.Contains(cp.PartyId))
            .GroupBy(cp => cp.PartyId)
            .Select(g => new { PartyId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PartyId, x => x.Count, cancellationToken);

        return new PaginatedResponse<PartyDto>
        {
            Data = paginatedList.Items
                .Select(p => PartyMapper.ToDto(p, caseCounts.GetValueOrDefault(p.PartyId)))
                .ToList(),
            Pagination = new Pagination
            {
                Page = paginatedList.Page,
                PageSize = paginatedList.PageSize,
                TotalItems = paginatedList.TotalItems,
                TotalPages = paginatedList.TotalPages
            }
        };
    }
}
