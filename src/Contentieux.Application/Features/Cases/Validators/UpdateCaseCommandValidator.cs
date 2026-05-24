using Contentieux.Application.Features.Cases.Commands;
using FluentValidation;

namespace Contentieux.Application.Features.Cases.Validators;

public class UpdateCaseCommandValidator : AbstractValidator<UpdateCaseCommand>
{
    public UpdateCaseCommandValidator()
    {
        RuleFor(x => x.CaseId)
            .GreaterThan(0);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.CategoryId)
            .GreaterThan(0);

        RuleFor(x => x.CourtId)
            .GreaterThan(0);
    }
}
