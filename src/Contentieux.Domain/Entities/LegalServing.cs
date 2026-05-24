using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class LegalServing
{
    public int ServingId { get; set; }
    public int CaseId { get; set; }
    public int IntermediaryId { get; set; }
    public ServingType ServingType { get; set; }
    public DateTime ServingDate { get; set; }
    public string ServedTo { get; set; } = string.Empty;
    public string ServedDocument { get; set; } = string.Empty;
    public bool IsSuccessful { get; set; } = true;
    public string? FailureReason { get; set; }
    public bool TriggersDeadline { get; set; }
    public string? PvNumber { get; set; }
    public int? DocumentId { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public Case Case { get; set; } = null!;
    public Intermediary Intermediary { get; set; } = null!;
    public Document? Document { get; set; }
    public User CreatedByUser { get; set; } = null!;
}
