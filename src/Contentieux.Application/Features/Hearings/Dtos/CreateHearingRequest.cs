namespace Contentieux.Application.Features.Hearings.Dtos;

public class CreateHearingRequest
{
    public int CaseId { get; set; }
    public DateTime HearingDate { get; set; }
    public string HearingType { get; set; } = string.Empty;
    public string? CourtRoom { get; set; }
}
