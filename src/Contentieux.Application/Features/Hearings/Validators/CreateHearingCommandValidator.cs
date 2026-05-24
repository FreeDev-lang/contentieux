using Contentieux.Application.Features.Hearings.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Hearings.Validators;

public class CreateHearingCommandValidator : AbstractValidator<CreateHearingCommand>
{
    public CreateHearingCommandValidator()
    {
        RuleFor(x => x.CaseId)
            .GreaterThan(0);

        RuleFor(x => x.HearingDate)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow);

        RuleFor(x => x.HearingType)
            .NotEmpty()
            .Must(value => Enum.TryParse<HearingType>(value, true, out _))
            .WithMessage("Invalid hearing type.");
    }
}
