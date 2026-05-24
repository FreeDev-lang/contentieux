using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Jobs;

public class CheckDeadlinesJob
{
    private readonly ContentieuxDbContext _context;
    private readonly INotificationService _notificationService;

    public CheckDeadlinesJob(ContentieuxDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task ExecuteAsync()
    {
        var today = DateTime.UtcNow.Date;

        var deadlines = await _context.Deadlines
            .Include(d => d.Case)
            .Where(d => d.Status == DeadlineStatus.Actif)
            .ToListAsync();

        var settings = await _context.DeadlineSettings.ToListAsync();
        var settingsByType = settings.ToDictionary(s => s.DeadlineType);

        foreach (var deadline in deadlines)
        {
            var daysRemaining = (deadline.EndDate.Date - today).Days;

            if (!settingsByType.TryGetValue(deadline.DeadlineType, out var setting))
            {
                continue;
            }

            var alertDays = ParseAlertDays(setting.AlertDaysBefore);

            if (!alertDays.Contains(daysRemaining))
            {
                continue;
            }

            var userId = deadline.Case.AssignedTo ?? deadline.Case.CreatedBy;
            var severity = daysRemaining <= 3
                ? NotificationSeverity.Critical
                : daysRemaining <= 7
                    ? NotificationSeverity.Warning
                    : NotificationSeverity.Info;

            await _notificationService.CreateAsync(
                userId,
                deadline.CaseId,
                NotificationType.DeadlineAlert,
                $"Echeance {deadline.DeadlineType}",
                $"L'echeance {deadline.DeadlineType} du dossier {deadline.Case.ReferenceNumber} expire dans {daysRemaining} jour(s) ({deadline.EndDate:dd/MM/yyyy}).",
                severity,
                $"/cases/{deadline.CaseId}/deadlines");
        }
    }

    private static HashSet<int> ParseAlertDays(string alertDaysBefore)
    {
        return alertDaysBefore
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(value => int.TryParse(value, out var days) ? days : (int?)null)
            .Where(days => days.HasValue)
            .Select(days => days!.Value)
            .ToHashSet();
    }
}
