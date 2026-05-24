using Contentieux.Application.Features.Contracts.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Contracts.Validators;

public class CreateContractCommandValidator : AbstractValidator<CreateContractCommand>
{
    public CreateContractCommandValidator()
    {
        RuleFor(x => x.IntermediaryId)
            .GreaterThan(0);

        RuleFor(x => x.ContractNumber)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.ContractType)
            .NotEmpty()
            .Must(value => Enum.TryParse<ContractType>(value, true, out _))
            .WithMessage("Invalid contract type.");

        RuleFor(x => x.StartDate)
            .NotEmpty();

        RuleFor(x => x.FeeType)
            .NotEmpty()
            .Must(value => Enum.TryParse<FeeType>(value, true, out _))
            .WithMessage("Invalid fee type.");

        When(x => x.EndDate.HasValue, () =>
        {
            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate);
        });
    }
}
