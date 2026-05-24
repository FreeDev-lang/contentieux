using Contentieux.Application.Features.Judgments.Dtos;
using Contentieux.Domain.Entities;

namespace Contentieux.Application.Features.Judgments;

internal static class JudgmentMapper
{
    public static JudgmentDto ToDto(Judgment judgment)
    {
        return new JudgmentDto
        {
            JudgmentId = judgment.JudgmentId,
            CaseId = judgment.CaseId,
            CaseReference = judgment.Case.ReferenceNumber,
            JudgmentDate = judgment.JudgmentDate,
            JudgmentNumber = judgment.JudgmentNumber,
            DecisionSummary = judgment.DecisionSummary,
            Result = judgment.Result.ToString(),
            FinancialImpactType = judgment.FinancialImpactType.ToString(),
            Amount = judgment.Amount,
            NotificationDate = judgment.NotificationDate,
            IsContradictory = judgment.IsContradictory,
            IsExecutable = judgment.IsExecutable,
            DocumentId = judgment.DocumentId,
            CreatedByName = judgment.CreatedByUser.FullName,
            CreatedAt = judgment.CreatedAt
        };
    }
}
