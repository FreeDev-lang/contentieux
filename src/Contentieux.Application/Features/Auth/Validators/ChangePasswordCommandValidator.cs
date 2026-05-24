using Contentieux.Application.Features.Auth.Commands;
using FluentValidation;

namespace Contentieux.Application.Features.Auth.Validators;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .Must(ChangePasswordCommandHandler.IsPasswordComplex)
            .WithMessage("New password must be at least 8 characters and contain one uppercase letter, one digit, and one special character.");
    }
}
