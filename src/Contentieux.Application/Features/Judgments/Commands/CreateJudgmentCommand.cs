using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Judgments.Commands;

[RequirePermission("judgments.create")]
public class CreateJudgmentCommand : IRequest<int>
{
    public int CaseId { get; set; }
    public DateTime JudgmentDate { get; set; }
    public string? JudgmentNumber { get; set; }
    public string DecisionSummary { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public string FinancialImpactType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool IsContradictory { get; set; } = true;
    public bool IsExecutable { get; set; }
}
