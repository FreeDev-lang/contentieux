using Contentieux.Application.Features.Admin.Commands;
using FluentValidation;

namespace Contentieux.Application.Features.Admin.Validators;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress().MaximumLength(150);

        RuleFor(x => x.FullName)
            .NotEmpty().MaximumLength(100);

        RuleFor(x => x.RoleId)
            .GreaterThan(0);

        RuleFor(x => x.DirectionId)
            .GreaterThan(0);
    }
}
