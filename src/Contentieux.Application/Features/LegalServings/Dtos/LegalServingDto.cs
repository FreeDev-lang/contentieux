namespace Contentieux.Application.Features.LegalServings.Dtos;

public class LegalServingDto
{
    public int ServingId { get; set; }
    public int CaseId { get; set; }
    public string CaseReference { get; set; } = string.Empty;
    public int IntermediaryId { get; set; }
    public string IntermediaryName { get; set; } = string.Empty;
    public string ServingType { get; set; } = string.Empty;
    public DateTime ServingDate { get; set; }
    public string ServedTo { get; set; } = string.Empty;
    public string ServedDocument { get; set; } = string.Empty;
    public bool IsSuccessful { get; set; }
    public string? FailureReason { get; set; }
    public bool TriggersDeadline { get; set; }
    public string? PvNumber { get; set; }
    public int? DocumentId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
