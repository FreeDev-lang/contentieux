using Contentieux.Application.Features.Templates.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Templates.Validators;

public class CreateTemplateCommandValidator : AbstractValidator<CreateTemplateCommand>
{
    public CreateTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.TemplateCategory)
            .NotEmpty()
            .Must(value => Enum.TryParse<TemplateCategory>(value, true, out _))
            .WithMessage("Invalid template category.");

        RuleFor(x => x.Content)
            .NotEmpty();
    }
}
