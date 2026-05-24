namespace Contentieux.Application.Features.Notifications.Dtos;

public class NotificationDto
{
    public int NotificationId { get; set; }
    public int? CaseId { get; set; }
    public string? CaseReference { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public string? LinkUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
