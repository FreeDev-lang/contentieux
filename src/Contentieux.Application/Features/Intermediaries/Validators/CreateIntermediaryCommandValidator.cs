using Contentieux.Application.Features.Intermediaries.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Intermediaries.Validators;

public class CreateIntermediaryCommandValidator : AbstractValidator<CreateIntermediaryCommand>
{
    public CreateIntermediaryCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.IntermediaryType)
            .NotEmpty()
            .Must(value => Enum.TryParse<IntermediaryType>(value, true, out _))
            .WithMessage("Invalid intermediary type.");

        RuleFor(x => x.LicenseNumber)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}
