using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Hearings.Commands;

[RequirePermission("hearings.update")]
public class UpdateHearingOutcomeCommand : IRequest<Unit>
{
    public int HearingId { get; set; }
    public string Outcome { get; set; } = string.Empty;
    public string? OutcomeNotes { get; set; }
    public DateTime? NextHearingDate { get; set; }
    public int? ExpertIntermediaryId { get; set; }
}
