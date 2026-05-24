namespace Contentieux.Application.Features.Hearings.Dtos;

public class HearingDto
{
    public int HearingId { get; set; }
    public int CaseId { get; set; }
    public string CaseReference { get; set; } = string.Empty;
    public string CaseTitle { get; set; } = string.Empty;
    public DateTime HearingDate { get; set; }
    public string HearingType { get; set; } = string.Empty;
    public string? CourtRoom { get; set; }
    public string? Outcome { get; set; }
    public string? OutcomeNotes { get; set; }
    public int? NextHearingId { get; set; }
    public DateTime? NextHearingDate { get; set; }
    public bool? IsAttended { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
