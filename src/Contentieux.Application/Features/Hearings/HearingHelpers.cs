using Contentieux.Application.Features.Hearings.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;

namespace Contentieux.Application.Features.Hearings;

internal static class HearingMapper
{
    public static HearingDto ToDto(Hearing hearing)
    {
        return new HearingDto
        {
            HearingId = hearing.HearingId,
            CaseId = hearing.CaseId,
            CaseReference = hearing.Case.ReferenceNumber,
            CaseTitle = hearing.Case.Title,
            HearingDate = hearing.HearingDate,
            HearingType = hearing.HearingType.ToString(),
            CourtRoom = hearing.CourtRoom,
            Outcome = hearing.Outcome?.ToString(),
            OutcomeNotes = hearing.OutcomeNotes,
            NextHearingId = hearing.NextHearingId,
            NextHearingDate = hearing.NextHearing?.HearingDate,
            IsAttended = hearing.IsAttended,
            CreatedByName = hearing.CreatedByUser.FullName,
            CreatedAt = hearing.CreatedAt
        };
    }

    public static CalendarEventDto ToCalendarEventDto(Hearing hearing)
    {
        return new CalendarEventDto
        {
            HearingId = hearing.HearingId,
            CaseId = hearing.CaseId,
            CaseReference = hearing.Case.ReferenceNumber,
            Title = hearing.Case.Title,
            HearingDate = hearing.HearingDate,
            HearingType = hearing.HearingType.ToString(),
            Outcome = hearing.Outcome?.ToString(),
            CourtName = hearing.Case.Court.CourtName
        };
    }
}

internal static class HearingReminderScheduler
{
    public static async Task ScheduleAsync(INotificationService notificationService, Case caseEntity, Hearing hearing)
    {
        var userId = caseEntity.AssignedTo ?? caseEntity.CreatedBy;

        await notificationService.CreateAsync(
            userId,
            caseEntity.CaseId,
            NotificationType.HearingReminder,
            "Rappel audience",
            $"Audience prevue le {hearing.HearingDate:dd/MM/yyyy HH:mm} pour le dossier {caseEntity.ReferenceNumber}.",
            NotificationSeverity.Info,
            $"/cases/{caseEntity.CaseId}");
    }
}
