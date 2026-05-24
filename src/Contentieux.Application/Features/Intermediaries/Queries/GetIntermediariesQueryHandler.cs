using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Intermediaries.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Intermediaries.Queries;

public class GetIntermediariesQueryHandler : IRequestHandler<GetIntermediariesQuery, PaginatedResponse<IntermediaryDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetIntermediariesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedResponse<IntermediaryDto>> Handle(GetIntermediariesQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Intermediary>()
            .Query()
            .AsNoTracking()
            .AsQueryable();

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

        var orderedQuery = query.OrderBy(i => i.FullName);

        var paginatedList = await PaginatedList<Intermediary>.CreateAsync(
            orderedQuery,
            request.Page,
            request.PageSize,
            cancellationToken);

        var intermediaryIds = paginatedList.Items.Select(i => i.IntermediaryId).ToList();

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

        return new PaginatedResponse<IntermediaryDto>
        {
            Data = paginatedList.Items
                .Select(i => IntermediaryMapper.ToDto(
                    i,
                    caseCounts.GetValueOrDefault(i.IntermediaryId),
                    invoiceTotals.GetValueOrDefault(i.IntermediaryId)))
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
