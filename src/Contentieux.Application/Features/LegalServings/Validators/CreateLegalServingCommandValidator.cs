using Contentieux.Application.Features.LegalServings.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.LegalServings.Validators;

public class CreateLegalServingCommandValidator : AbstractValidator<CreateLegalServingCommand>
{
    public CreateLegalServingCommandValidator()
    {
        RuleFor(x => x.CaseId)
            .GreaterThan(0);

        RuleFor(x => x.IntermediaryId)
            .GreaterThan(0);

        RuleFor(x => x.ServingType)
            .NotEmpty()
            .Must(value => Enum.TryParse<ServingType>(value, true, out _))
            .WithMessage("Invalid serving type.");

        RuleFor(x => x.ServingDate)
            .NotEmpty();

        RuleFor(x => x.ServedTo)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.ServedDocument)
            .NotEmpty()
            .MaximumLength(100);
    }
}
