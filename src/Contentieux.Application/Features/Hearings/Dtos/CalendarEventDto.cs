namespace Contentieux.Application.Features.Hearings.Dtos;

public class CalendarEventDto
{
    public int HearingId { get; set; }
    public int CaseId { get; set; }
    public string CaseReference { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime HearingDate { get; set; }
    public string HearingType { get; set; } = string.Empty;
    public string? Outcome { get; set; }
    public string CourtName { get; set; } = string.Empty;
}
