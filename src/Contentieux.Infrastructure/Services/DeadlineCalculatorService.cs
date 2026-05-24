using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Services;

public class DeadlineCalculatorService : IDeadlineCalculatorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ContentieuxDbContext _context;
    private readonly INotificationService _notificationService;

    public DeadlineCalculatorService(
        IUnitOfWork unitOfWork,
        ContentieuxDbContext context,
        INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _context = context;
        _notificationService = notificationService;
    }

    public async Task CalculateAndCreateDeadlinesAsync(int judgmentId, DateTime notificationDate)
    {
        var judgment = await _context.Judgments
            .Include(j => j.Case)
            .FirstOrDefaultAsync(j => j.JudgmentId == judgmentId);

        if (judgment is null)
        {
            return;
        }

        var existingTypes = await _context.Deadlines
            .Where(d => d.JudgmentId == judgmentId)
            .Select(d => d.DeadlineType)
            .ToListAsync();

        var caseEntity = judgment.Case;
        var relevantTypes = GetRelevantDeadlineTypes(caseEntity.CaseNature, judgment.IsContradictory)
            .Where(type => !existingTypes.Contains(type))
            .ToList();

        if (relevantTypes.Count == 0)
        {
            return;
        }

        var settings = await _context.DeadlineSettings
            .Where(s => relevantTypes.Contains(s.DeadlineType))
            .ToListAsync();

        var now = DateTime.UtcNow;
        var startDate = notificationDate.Date;
        var notifyUserId = caseEntity.AssignedTo ?? caseEntity.CreatedBy;

        foreach (var setting in settings)
        {
            var endDate = startDate.AddDays(setting.DurationDays);

            var deadline = new Deadline
            {
                CaseId = caseEntity.CaseId,
                JudgmentId = judgment.JudgmentId,
                DeadlineType = setting.DeadlineType,
                StartDate = startDate,
                DurationDays = setting.DurationDays,
                EndDate = endDate,
                Status = DeadlineStatus.Actif,
                CreatedAt = now
            };

            await _unitOfWork.Deadlines.AddAsync(deadline);

            await ScheduleAlertNotificationsAsync(caseEntity, setting, endDate, notifyUserId);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task ScheduleAlertNotificationsAsync(
        Case caseEntity,
        DeadlineSetting setting,
        DateTime endDate,
        int notifyUserId)
    {
        var alertDays = setting.AlertDaysBefore
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(value => int.TryParse(value, out var days) ? days : (int?)null)
            .Where(days => days.HasValue)
            .Select(days => days!.Value);

        foreach (var daysBefore in alertDays)
        {
            await _notificationService.CreateAsync(
                notifyUserId,
                caseEntity.CaseId,
                NotificationType.DeadlineAlert,
                $"Rappel echeance {setting.DeadlineType}",
                $"L'echeance {setting.DeadlineType} de l'affaire {caseEntity.ReferenceNumber} expire dans {daysBefore} jour(s) ({endDate:dd/MM/yyyy}).",
                daysBefore <= 3 ? NotificationSeverity.Critical : NotificationSeverity.Warning,
                $"/cases/{caseEntity.CaseId}/deadlines");
        }
    }

    private static IEnumerable<DeadlineType> GetRelevantDeadlineTypes(CaseNature caseNature, bool isContradictory)
    {
        return caseNature switch
        {
            CaseNature.PremiereInstance when isContradictory => new[] { DeadlineType.Appel },
            CaseNature.PremiereInstance => new[] { DeadlineType.Appel, DeadlineType.Opposition },
            CaseNature.Appel => new[] { DeadlineType.Cassation },
            _ => Array.Empty<DeadlineType>()
        };
    }
}
