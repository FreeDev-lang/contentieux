using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Contentieux.Infrastructure.Jobs;

public class CleanupNotificationsJob
{
    private readonly ContentieuxDbContext _context;
    private readonly ILogger<CleanupNotificationsJob> _logger;

    public CleanupNotificationsJob(ContentieuxDbContext context, ILogger<CleanupNotificationsJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);

        var deleted = await _context.Notifications
            .Where(n => n.IsRead && n.CreatedAt < sixMonthsAgo)
            .ExecuteDeleteAsync();

        _logger.LogInformation("CleanupNotificationsJob: Deleted {Count} read notifications older than 6 months", deleted);
    }
}
