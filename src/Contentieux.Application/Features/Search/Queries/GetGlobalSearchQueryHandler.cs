using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Cases;
using Contentieux.Application.Features.Intermediaries;
using Contentieux.Application.Features.Parties;
using Contentieux.Application.Features.Search.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Search.Queries;

public class GetGlobalSearchQueryHandler : IRequestHandler<GetGlobalSearchQuery, GlobalSearchResultDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetGlobalSearchQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<GlobalSearchResultDto> Handle(GetGlobalSearchQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Q) || request.Q.Trim().Length < 3)
        {
            throw new BadRequestException("Search query must be at least 3 characters.");
        }

        var searchTerm = request.Q.Trim();

        var casesQuery = _unitOfWork.Cases.Query().AsNoTracking().AsQueryable();

        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, null);
        if (directionId.HasValue)
        {
            casesQuery = casesQuery.Where(c => c.DirectionId == directionId.Value);
        }

        casesQuery = casesQuery.Where(c =>
            c.ReferenceNumber.Contains(searchTerm) ||
            c.Title.Contains(searchTerm));

        var cases = await CaseQueryBuilder.ProjectToListDto(casesQuery)
            .OrderByDescending(c => c.CreatedAt)
            .Take(5)
            .ToListAsync(cancellationToken);

        var parties = await _unitOfWork.Repository<Party>()
            .Query()
            .AsNoTracking()
            .Where(p =>
                p.FullName.Contains(searchTerm) ||
                (p.Nin != null && p.Nin.Contains(searchTerm)))
            .OrderBy(p => p.FullName)
            .Take(5)
            .ToListAsync(cancellationToken);

        var partyIds = parties.Select(p => p.PartyId).ToList();
        var partyCaseCounts = partyIds.Count == 0
            ? new Dictionary<int, int>()
            : await _unitOfWork.Repository<CaseParty>()
                .Query()
                .AsNoTracking()
                .Where(cp => partyIds.Contains(cp.PartyId))
                .GroupBy(cp => cp.PartyId)
                .Select(g => new { PartyId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.PartyId, x => x.Count, cancellationToken);

        var intermediaries = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .AsNoTracking()
            .Where(i =>
                i.FullName.Contains(searchTerm) ||
                i.LicenseNumber.Contains(searchTerm))
            .OrderBy(i => i.FullName)
            .Take(5)
            .ToListAsync(cancellationToken);

        var intermediaryIds = intermediaries.Select(i => i.IntermediaryId).ToList();
        var intermediaryCaseCounts = intermediaryIds.Count == 0
            ? new Dictionary<int, int>()
            : await _unitOfWork.Repository<CaseIntermediary>()
                .Query()
                .AsNoTracking()
                .Where(ci => intermediaryIds.Contains(ci.IntermediaryId))
                .GroupBy(ci => ci.IntermediaryId)
                .Select(g => new { IntermediaryId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.IntermediaryId, x => x.Count, cancellationToken);

        var intermediaryInvoiceTotals = intermediaryIds.Count == 0
            ? new Dictionary<int, decimal>()
            : await _unitOfWork.Repository<Invoice>()
                .Query()
                .AsNoTracking()
                .Where(i => intermediaryIds.Contains(i.IntermediaryId) && i.Status != InvoiceStatus.Rejetee)
                .GroupBy(i => i.IntermediaryId)
                .Select(g => new { IntermediaryId = g.Key, Total = g.Sum(i => i.AmountTtc) })
                .ToDictionaryAsync(x => x.IntermediaryId, x => x.Total, cancellationToken);

        return new GlobalSearchResultDto
        {
            Cases = cases,
            Parties = parties
                .Select(p => PartyMapper.ToDto(p, partyCaseCounts.GetValueOrDefault(p.PartyId)))
                .ToList(),
            Intermediaries = intermediaries
                .Select(i => IntermediaryMapper.ToDto(
                    i,
                    intermediaryCaseCounts.GetValueOrDefault(i.IntermediaryId),
                    intermediaryInvoiceTotals.GetValueOrDefault(i.IntermediaryId)))
                .ToList()
        };
    }
}
