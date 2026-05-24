using MediatR;

namespace Contentieux.Application.Features.LegalServings.Commands;

public class CreateLegalServingCommand : IRequest<int>
{
    public int CaseId { get; set; }
    public int IntermediaryId { get; set; }
    public string ServingType { get; set; } = string.Empty;
    public DateTime ServingDate { get; set; }
    public string ServedTo { get; set; } = string.Empty;
    public string ServedDocument { get; set; } = string.Empty;
    public bool IsSuccessful { get; set; } = true;
    public string? FailureReason { get; set; }
    public bool TriggersDeadline { get; set; }
    public string? PvNumber { get; set; }
}
