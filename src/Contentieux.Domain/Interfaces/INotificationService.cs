using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Interfaces;

public interface INotificationService
{
    Task CreateAsync(int userId, int? caseId, NotificationType type, string title, string message, NotificationSeverity severity = NotificationSeverity.Info, string? linkUrl = null);
    Task NotifyRoleAsync(string roleName, int directionId, int? caseId, NotificationType type, string title, string message, NotificationSeverity severity = NotificationSeverity.Info, string? linkUrl = null);
}
