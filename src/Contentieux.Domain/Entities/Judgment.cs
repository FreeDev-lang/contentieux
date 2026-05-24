using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Judgment : BaseEntity
{
    public int JudgmentId { get; set; }
    public int CaseId { get; set; }
    public DateTime JudgmentDate { get; set; }
    public string? JudgmentNumber { get; set; }
    public string DecisionSummary { get; set; } = string.Empty;
    public JudgmentResult Result { get; set; }
    public FinancialImpactType FinancialImpactType { get; set; } = FinancialImpactType.Aucun;
    public decimal Amount { get; set; }
    public DateTime? NotificationDate { get; set; }
    public bool IsContradictory { get; set; } = true;
    public bool IsExecutable { get; set; }
    public int? DocumentId { get; set; }
    public int CreatedBy { get; set; }

    public Case Case { get; set; } = null!;
    public Document? Document { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public ICollection<Deadline> Deadlines { get; set; } = new List<Deadline>();
}
