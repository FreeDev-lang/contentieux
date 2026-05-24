using Contentieux.Application.Features.Intermediaries.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Intermediaries.Queries;

public class SearchIntermediariesQueryHandler : IRequestHandler<SearchIntermediariesQuery, List<IntermediaryDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchIntermediariesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<IntermediaryDto>> Handle(SearchIntermediariesQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Intermediary>()
            .Query()
            .AsNoTracking()
            .Where(i => i.IsActive);

        if (!string.IsNullOrWhiteSpace(request.Type) &&
            Enum.TryParse<IntermediaryType>(request.Type, true, out var intermediaryType))
        {
            query = query.Where(i => i.IntermediaryType == intermediaryType);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(i =>
                i.FullName.Contains(request.Search) ||
                i.LicenseNumber.Contains(request.Search));
        }

        var intermediaries = await query
            .OrderBy(i => i.FullName)
            .Take(10)
            .ToListAsync(cancellationToken);

        var intermediaryIds = intermediaries.Select(i => i.IntermediaryId).ToList();

        var caseCounts = await _unitOfWork.Repository<CaseIntermediary>()
            .Query()
            .AsNoTracking()
            .Where(ci => intermediaryIds.Contains(ci.IntermediaryId))
            .GroupBy(ci => ci.IntermediaryId)
            .Select(g => new { IntermediaryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.IntermediaryId, x => x.Count, cancellationToken);

        var invoiceTotals = await _unitOfWork.Repository<Invoice>()
            .Query()
            .AsNoTracking()
            .Where(i => intermediaryIds.Contains(i.IntermediaryId) && i.Status != InvoiceStatus.Rejetee)
            .GroupBy(i => i.IntermediaryId)
            .Select(g => new { IntermediaryId = g.Key, Total = g.Sum(i => i.AmountTtc) })
            .ToDictionaryAsync(x => x.IntermediaryId, x => x.Total, cancellationToken);

        return intermediaries
            .Select(i => IntermediaryMapper.ToDto(
                i,
                caseCounts.GetValueOrDefault(i.IntermediaryId),
                invoiceTotals.GetValueOrDefault(i.IntermediaryId)))
            .ToList();
    }
}
