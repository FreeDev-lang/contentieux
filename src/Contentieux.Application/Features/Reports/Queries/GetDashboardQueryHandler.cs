using Contentieux.Application.Common;
using Contentieux.Application.Features.Hearings;
using Contentieux.Application.Features.Notifications;
using Contentieux.Application.Features.Reports.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Reports.Queries;

public class GetDashboardQueryHandler : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetDashboardQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, null);
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEnd = monthStart.AddMonths(1);
        var criticalDeadlineEnd = now.Date.AddDays(7);

        var casesQuery = ReportFilters.ApplyDirectionFilter(_unitOfWork.Cases.Query(), directionId);

        var openCasesCount = await casesQuery
            .CountAsync(c => !ReportFilters.ClosedStatuses.Contains(c.Status), cancellationToken);

        var hearingsQuery = _unitOfWork.Hearings.Query().Include(h => h.Case).AsQueryable();

        if (directionId.HasValue)
        {
            hearingsQuery = hearingsQuery.Where(h => h.Case.DirectionId == directionId.Value);
        }

        var hearingsThisMonth = await hearingsQuery
            .CountAsync(h => h.HearingDate >= monthStart && h.HearingDate < monthEnd, cancellationToken);

        var deadlinesQuery = _unitOfWork.Deadlines
            .Query()
            .Include(d => d.Case)
            .Where(d => d.Status == DeadlineStatus.Actif &&
                        d.EndDate.Date >= now.Date &&
                        d.EndDate.Date <= criticalDeadlineEnd);

        if (directionId.HasValue)
        {
            deadlinesQuery = deadlinesQuery.Where(d => d.Case.DirectionId == directionId.Value);
        }

        var criticalDeadlines = await deadlinesQuery.CountAsync(cancellationToken);

        var invoicesQuery = _unitOfWork.Repository<Invoice>()
            .Query()
            .Include(i => i.Case)
            .Where(i => ReportFilters.PendingInvoiceStatuses.Contains(i.Status));

        if (directionId.HasValue)
        {
            invoicesQuery = invoicesQuery.Where(i => i.Case.DirectionId == directionId.Value);
        }

        var pendingInvoices = await invoicesQuery.ToListAsync(cancellationToken);

        var recentAlerts = await _unitOfWork.Notifications
            .Query()
            .AsNoTracking()
            .Include(n => n.Case)
            .Where(n => n.UserId == _currentUserService.UserId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(5)
            .ToListAsync(cancellationToken);

        var upcomingHearings = await hearingsQuery
            .AsNoTracking()
            .Include(h => h.Case)
            .Include(h => h.NextHearing)
            .Include(h => h.CreatedByUser)
            .Where(h => h.HearingDate >= now)
            .OrderBy(h => h.HearingDate)
            .Take(5)
            .ToListAsync(cancellationToken);

        var casesByStatus = await casesQuery
            .GroupBy(c => c.Status)
            .Select(g => new ChartDataPoint
            {
                Label = g.Key.ToString(),
                Value = g.Count()
            })
            .ToListAsync(cancellationToken);

        return new DashboardDto
        {
            OpenCasesCount = openCasesCount,
            HearingsThisMonth = hearingsThisMonth,
            CriticalDeadlines = criticalDeadlines,
            PendingInvoicesCount = pendingInvoices.Count,
            PendingInvoicesAmount = pendingInvoices.Sum(i => i.AmountTtc),
            RecentAlerts = recentAlerts.Select(NotificationMapper.ToDto).ToList(),
            UpcomingHearings = upcomingHearings.Select(HearingMapper.ToDto).ToList(),
            CasesByStatusChart = casesByStatus
        };
    }
}
