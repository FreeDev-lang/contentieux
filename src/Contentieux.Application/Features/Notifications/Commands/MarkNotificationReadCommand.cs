using MediatR;

namespace Contentieux.Application.Features.Notifications.Commands;

public class MarkNotificationReadCommand : IRequest<Unit>
{
    public int NotificationId { get; set; }
}
