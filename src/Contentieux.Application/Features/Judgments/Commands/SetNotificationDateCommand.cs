using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Judgments.Commands;

[RequirePermission("judgments.create")]
public class SetNotificationDateCommand : IRequest<Unit>
{
    public int JudgmentId { get; set; }
    public DateTime NotificationDate { get; set; }
}
