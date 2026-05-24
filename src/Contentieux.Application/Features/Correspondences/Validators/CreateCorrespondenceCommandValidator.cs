using Contentieux.Application.Features.Correspondences.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Correspondences.Validators;

public class CreateCorrespondenceCommandValidator : AbstractValidator<CreateCorrespondenceCommand>
{
    public CreateCorrespondenceCommandValidator()
    {
        RuleFor(x => x.CaseId)
            .GreaterThan(0);

        RuleFor(x => x.Direction)
            .NotEmpty()
            .Must(value => Enum.TryParse<CorrespondenceDirection>(value, true, out _))
            .WithMessage("Invalid correspondence direction.");

        RuleFor(x => x.CorrespondenceDate)
            .NotEmpty();

        RuleFor(x => x.Subject)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.DeliveryMethod)
            .NotEmpty()
            .Must(value => Enum.TryParse<DeliveryMethod>(value, true, out _))
            .WithMessage("Invalid delivery method.");
    }
}
