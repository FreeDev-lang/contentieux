using Contentieux.Application.Features.Deadlines.Commands;
using FluentValidation;

namespace Contentieux.Application.Features.Deadlines.Validators;

public class TreatDeadlineCommandValidator : AbstractValidator<TreatDeadlineCommand>
{
    public TreatDeadlineCommandValidator()
    {
        RuleFor(x => x.DeadlineId)
            .GreaterThan(0);

        RuleFor(x => x.TreatedDate)
            .NotEmpty()
            .LessThanOrEqualTo(DateTime.UtcNow.Date.AddDays(1));
    }
}
