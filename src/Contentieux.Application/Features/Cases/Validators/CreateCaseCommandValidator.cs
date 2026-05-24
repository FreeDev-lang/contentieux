using Contentieux.Application.Features.Cases.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Cases.Validators;

public class CreateCaseCommandValidator : AbstractValidator<CreateCaseCommand>
{
    public CreateCaseCommandValidator()
    {
        RuleFor(x => x.ReferenceNumber)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.FilingDate)
            .NotEmpty()
            .LessThanOrEqualTo(DateTime.UtcNow.Date.AddDays(1));

        RuleFor(x => x.CategoryId)
            .GreaterThan(0);

        RuleFor(x => x.CourtId)
            .GreaterThan(0);

        RuleFor(x => x.CaseNature)
            .NotEmpty()
            .Must(value => Enum.TryParse<CaseNature>(value, true, out _))
            .WithMessage("Invalid case nature.");

        RuleFor(x => x.OurRole)
            .NotEmpty()
            .Must(value => Enum.TryParse<OurRole>(value, true, out _))
            .WithMessage("Invalid our role.");

        RuleFor(x => x.Parties)
            .NotEmpty();

        RuleFor(x => x.IntermediaryIds)
            .NotEmpty();
    }
}
