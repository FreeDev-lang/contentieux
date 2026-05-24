using Contentieux.Application.Features.Deadlines.Dtos;
using Contentieux.Domain.Entities;

namespace Contentieux.Application.Features.Deadlines;

internal static class DeadlineMapper
{
    public static DeadlineDto ToDto(Deadline deadline, DateTime today)
    {
        return new DeadlineDto
        {
            DeadlineId = deadline.DeadlineId,
            CaseId = deadline.CaseId,
            CaseReference = deadline.Case.ReferenceNumber,
            CaseTitle = deadline.Case.Title,
            JudgmentId = deadline.JudgmentId,
            DeadlineType = deadline.DeadlineType.ToString(),
            StartDate = deadline.StartDate,
            DurationDays = deadline.DurationDays,
            EndDate = deadline.EndDate,
            Status = deadline.Status.ToString(),
            TreatedDate = deadline.TreatedDate,
            DaysRemaining = (deadline.EndDate.Date - today).Days,
            Notes = deadline.Notes
        };
    }
}
