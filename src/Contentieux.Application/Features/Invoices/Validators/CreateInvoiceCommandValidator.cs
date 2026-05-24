using Contentieux.Application.Features.Invoices.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Invoices.Validators;

public class CreateInvoiceCommandValidator : AbstractValidator<CreateInvoiceCommand>
{
    public CreateInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceNumber)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.CaseId)
            .GreaterThan(0);

        RuleFor(x => x.IntermediaryId)
            .GreaterThan(0);

        RuleFor(x => x.InvoiceDate)
            .NotEmpty();

        RuleFor(x => x.AmountHt)
            .GreaterThan(0);

        RuleFor(x => x.AmountTtc)
            .GreaterThan(0)
            .GreaterThanOrEqualTo(x => x.AmountHt);

        RuleFor(x => x.InvoiceType)
            .NotEmpty()
            .Must(value => Enum.TryParse<InvoiceType>(value, true, out _))
            .WithMessage("Invalid invoice type.");
    }
}
