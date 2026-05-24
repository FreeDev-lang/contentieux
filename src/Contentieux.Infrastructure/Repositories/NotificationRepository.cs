using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Repositories;

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
    public NotificationRepository(ContentieuxDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<Notification>> GetByUserIdAsync(int userId, bool unreadOnly = false)
    {
        var query = DbSet.Where(n => n.UserId == userId);

        if (unreadOnly)
        {
            query = query.Where(n => !n.IsRead);
        }

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        return await DbSet.CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task MarkAllAsReadAsync(int userId)
    {
        var notifications = await DbSet
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        var now = DateTime.UtcNow;

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.ReadAt = now;
        }
    }
}
