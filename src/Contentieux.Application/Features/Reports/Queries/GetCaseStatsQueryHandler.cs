using Contentieux.Application.Common;
using Contentieux.Application.Features.Reports.Dtos;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Reports.Queries;

public class GetCaseStatsQueryHandler : IRequestHandler<GetCaseStatsQuery, CaseStatsDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetCaseStatsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<CaseStatsDto> Handle(GetCaseStatsQuery request, CancellationToken cancellationToken)
    {
        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, request.DirectionId);

        var query = _unitOfWork.Cases
            .Query()
            .AsNoTracking()
            .Include(c => c.Category)
            .Include(c => c.Direction)
            .AsQueryable();

        query = ReportFilters.ApplyDirectionFilter(query, directionId);

        if (request.Year.HasValue)
        {
            query = query.Where(c => c.FilingDate.Year == request.Year.Value);
        }

        var cases = await query.ToListAsync(cancellationToken);

        return new CaseStatsDto
        {
            TotalCases = cases.Count,
            ByStatus = cases
                .GroupBy(c => c.Status.ToString())
                .Select(g => new ChartDataPoint { Label = g.Key, Value = g.Count() })
                .OrderBy(p => p.Label)
                .ToList(),
            ByCategory = cases
                .GroupBy(c => c.Category.CategoryName)
                .Select(g => new ChartDataPoint { Label = g.Key, Value = g.Count() })
                .OrderByDescending(p => p.Value)
                .ToList(),
            ByYear = cases
                .GroupBy(c => c.FilingDate.Year)
                .Select(g => new ChartDataPoint { Label = g.Key.ToString(), Value = g.Count() })
                .OrderBy(p => p.Label)
                .ToList(),
            ByDirection = cases
                .GroupBy(c => c.Direction.DirectionName)
                .Select(g => new ChartDataPoint { Label = g.Key, Value = g.Count() })
                .OrderByDescending(p => p.Value)
                .ToList()
        };
    }
}
