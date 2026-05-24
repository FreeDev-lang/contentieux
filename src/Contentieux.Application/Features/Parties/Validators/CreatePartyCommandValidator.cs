using Contentieux.Application.Features.Parties.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Parties.Validators;

public class CreatePartyCommandValidator : AbstractValidator<CreatePartyCommand>
{
    public CreatePartyCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.PartyType)
            .NotEmpty()
            .Must(value => Enum.TryParse<PartyType>(value, true, out _))
            .WithMessage("Invalid party type.");

        RuleFor(x => x.Nin)
            .MaximumLength(18)
            .When(x => !string.IsNullOrWhiteSpace(x.Nin));

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}
