namespace Contentieux.Application.Features.Judgments.Dtos;

public class JudgmentDto
{
    public int JudgmentId { get; set; }
    public int CaseId { get; set; }
    public string CaseReference { get; set; } = string.Empty;
    public DateTime JudgmentDate { get; set; }
    public string? JudgmentNumber { get; set; }
    public string DecisionSummary { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public string FinancialImpactType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime? NotificationDate { get; set; }
    public bool IsContradictory { get; set; }
    public bool IsExecutable { get; set; }
    public int? DocumentId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
