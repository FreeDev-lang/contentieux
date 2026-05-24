using Contentieux.Application.Features.Hearings.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Hearings.Validators;

public class UpdateHearingOutcomeCommandValidator : AbstractValidator<UpdateHearingOutcomeCommand>
{
    public UpdateHearingOutcomeCommandValidator()
    {
        RuleFor(x => x.HearingId)
            .GreaterThan(0);

        RuleFor(x => x.Outcome)
            .NotEmpty()
            .Must(value => Enum.TryParse<HearingOutcome>(value, true, out _))
            .WithMessage("Invalid hearing outcome.");

        When(x => Enum.TryParse<HearingOutcome>(x.Outcome, true, out var outcome) && outcome == HearingOutcome.Renvoi, () =>
        {
            RuleFor(x => x.NextHearingDate)
                .NotNull()
                .GreaterThan(DateTime.UtcNow.Date)
                .WithMessage("Next hearing date is required for renvoi outcome.");
        });
    }
}
