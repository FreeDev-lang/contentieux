using Contentieux.Application.Features.Judgments.Commands;
using FluentValidation;

namespace Contentieux.Application.Features.Judgments.Validators;

public class SetNotificationDateCommandValidator : AbstractValidator<SetNotificationDateCommand>
{
    public SetNotificationDateCommandValidator()
    {
        RuleFor(x => x.JudgmentId)
            .GreaterThan(0);

        RuleFor(x => x.NotificationDate)
            .NotEmpty()
            .LessThanOrEqualTo(DateTime.UtcNow.Date.AddDays(1));
    }
}
