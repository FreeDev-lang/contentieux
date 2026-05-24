using Contentieux.Application.Features.Notifications.Dtos;
using Contentieux.Domain.Entities;

namespace Contentieux.Application.Features.Notifications;

internal static class NotificationMapper
{
    public static NotificationDto ToDto(Notification notification)
    {
        return new NotificationDto
        {
            NotificationId = notification.NotificationId,
            CaseId = notification.CaseId,
            CaseReference = notification.Case?.ReferenceNumber,
            NotificationType = notification.NotificationType.ToString(),
            Title = notification.Title,
            Message = notification.Message,
            Severity = notification.Severity.ToString(),
            IsRead = notification.IsRead,
            ReadAt = notification.ReadAt,
            LinkUrl = notification.LinkUrl,
            CreatedAt = notification.CreatedAt
        };
    }
}
