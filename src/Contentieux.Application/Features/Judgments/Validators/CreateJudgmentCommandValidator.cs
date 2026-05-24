using Contentieux.Application.Features.Judgments.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Judgments.Validators;

public class CreateJudgmentCommandValidator : AbstractValidator<CreateJudgmentCommand>
{
    public CreateJudgmentCommandValidator()
    {
        RuleFor(x => x.CaseId)
            .GreaterThan(0);

        RuleFor(x => x.JudgmentDate)
            .NotEmpty()
            .LessThanOrEqualTo(DateTime.UtcNow.Date.AddDays(1));

        RuleFor(x => x.DecisionSummary)
            .NotEmpty()
            .MaximumLength(5000);

        RuleFor(x => x.Result)
            .NotEmpty()
            .Must(value => Enum.TryParse<JudgmentResult>(value, true, out _))
            .WithMessage("Invalid judgment result.");

        RuleFor(x => x.FinancialImpactType)
            .NotEmpty()
            .Must(value => Enum.TryParse<FinancialImpactType>(value, true, out _))
            .WithMessage("Invalid financial impact type.");

        When(x => Enum.TryParse<FinancialImpactType>(x.FinancialImpactType, true, out var impactType) && impactType != FinancialImpactType.Aucun, () =>
        {
            RuleFor(x => x.Amount)
                .GreaterThanOrEqualTo(0);
        });
    }
}
