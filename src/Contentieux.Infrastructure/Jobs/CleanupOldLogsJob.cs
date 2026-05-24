using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Jobs;

public class CleanupOldLogsJob
{
    private readonly ContentieuxDbContext _context;

    public CleanupOldLogsJob(ContentieuxDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync()
    {
        var logCutoff = DateTime.UtcNow.AddYears(-3);

        var oldLogs = await _context.ActivityLogs
            .Where(l => l.CreatedAt < logCutoff)
            .ToListAsync();

        if (oldLogs.Count > 0)
        {
            _context.ActivityLogs.RemoveRange(oldLogs);
        }

        await _context.SaveChangesAsync();
    }
}
