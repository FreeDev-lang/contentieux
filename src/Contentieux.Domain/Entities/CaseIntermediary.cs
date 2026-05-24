using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class CaseIntermediary
{
    public int CaseIntermediaryId { get; set; }
    public int CaseId { get; set; }
    public int IntermediaryId { get; set; }
    public IntermediaryRole RoleInCase { get; set; }
    public DateTime AssignedDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public Case Case { get; set; } = null!;
    public Intermediary Intermediary { get; set; } = null!;
}
