namespace Contentieux.Application.Features.Hearings.Dtos;

public class UpdateHearingOutcomeRequest
{
    public string Outcome { get; set; } = string.Empty;
    public string? OutcomeNotes { get; set; }
    public DateTime? NextHearingDate { get; set; }
    public int? ExpertIntermediaryId { get; set; }
}
