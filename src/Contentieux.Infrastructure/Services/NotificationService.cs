using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly ContentieuxDbContext _context;

    public NotificationService(ContentieuxDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(
        int userId,
        int? caseId,
        NotificationType type,
        string title,
        string message,
        NotificationSeverity severity = NotificationSeverity.Info,
        string? linkUrl = null)
    {
        var today = DateTime.UtcNow.Date;
        var exists = await _context.Notifications.AnyAsync(n =>
            n.UserId == userId &&
            n.CaseId == caseId &&
            n.NotificationType == type &&
            n.IsRead == false &&
            n.CreatedAt >= today);

        if (exists)
            return;

        var notification = new Notification
        {
            UserId = userId,
            CaseId = caseId,
            NotificationType = type,
            Title = title,
            Message = message,
            Severity = severity,
            LinkUrl = linkUrl,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Notifications.AddAsync(notification);
        await _context.SaveChangesAsync();
    }

    public async Task NotifyRoleAsync(
        string roleName,
        int directionId,
        int? caseId,
        NotificationType type,
        string title,
        string message,
        NotificationSeverity severity = NotificationSeverity.Info,
        string? linkUrl = null)
    {
        var userIds = await _context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .Where(u => u.IsActive && u.DirectionId == directionId && u.Role.RoleName == roleName)
            .Select(u => u.UserId)
            .ToListAsync();

        foreach (var userId in userIds)
        {
            await CreateAsync(userId, caseId, type, title, message, severity, linkUrl);
        }
    }
}
