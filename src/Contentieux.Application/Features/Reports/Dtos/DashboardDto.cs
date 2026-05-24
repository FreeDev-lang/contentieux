using Contentieux.Application.Features.Hearings.Dtos;
using Contentieux.Application.Features.Notifications.Dtos;

namespace Contentieux.Application.Features.Reports.Dtos;

public class DashboardDto
{
    public int OpenCasesCount { get; set; }
    public int HearingsThisMonth { get; set; }
    public int CriticalDeadlines { get; set; }
    public int PendingInvoicesCount { get; set; }
    public decimal PendingInvoicesAmount { get; set; }
    public List<NotificationDto> RecentAlerts { get; set; } = new();
    public List<HearingDto> UpcomingHearings { get; set; } = new();
    public List<ChartDataPoint> CasesByStatusChart { get; set; } = new();
}
