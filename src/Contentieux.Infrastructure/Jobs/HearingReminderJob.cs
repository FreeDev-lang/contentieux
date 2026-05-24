using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Jobs;

public class HearingReminderJob
{
    private readonly ContentieuxDbContext _context;
    private readonly INotificationService _notificationService;

    public HearingReminderJob(ContentieuxDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task ExecuteAsync()
    {
        var now = DateTime.UtcNow;
        var windowEnd = now.AddHours(48);

        var hearings = await _context.Hearings
            .Include(h => h.Case)
            .Where(h => h.Outcome == null && h.HearingDate >= now && h.HearingDate <= windowEnd)
            .ToListAsync();

        foreach (var hearing in hearings)
        {
            var userId = hearing.Case.AssignedTo ?? hearing.Case.CreatedBy;

            await _notificationService.CreateAsync(
                userId,
                hearing.CaseId,
                NotificationType.HearingReminder,
                "Rappel audience",
                $"Audience prevue le {hearing.HearingDate:dd/MM/yyyy HH:mm} pour le dossier {hearing.Case.ReferenceNumber}.",
                NotificationSeverity.Info,
                $"/cases/{hearing.CaseId}");
        }
    }
}
