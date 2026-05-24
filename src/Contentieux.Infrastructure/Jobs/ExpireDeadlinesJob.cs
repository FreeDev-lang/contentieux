using Contentieux.Domain.Enums;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Jobs;

public class ExpireDeadlinesJob
{
    private readonly ContentieuxDbContext _context;

    public ExpireDeadlinesJob(ContentieuxDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync()
    {
        var today = DateTime.UtcNow.Date;
        var now = DateTime.UtcNow;

        var overdueDeadlines = await _context.Deadlines
            .Include(d => d.Case)
            .Where(d => d.Status == DeadlineStatus.Actif && d.EndDate.Date < today)
            .ToListAsync();

        if (overdueDeadlines.Count == 0)
        {
            return;
        }

        foreach (var deadline in overdueDeadlines)
        {
            deadline.Status = DeadlineStatus.Expire;
        }

        await _context.SaveChangesAsync();

        var caseIds = overdueDeadlines.Select(d => d.CaseId).Distinct().ToList();

        foreach (var caseId in caseIds)
        {
            var caseDeadlines = await _context.Deadlines
                .Where(d => d.CaseId == caseId)
                .ToListAsync();

            if (caseDeadlines.Count == 0)
            {
                continue;
            }

            if (caseDeadlines.Any(d => d.Status == DeadlineStatus.Actif))
            {
                continue;
            }

            if (!caseDeadlines.All(d => d.Status == DeadlineStatus.Expire))
            {
                continue;
            }

            var caseEntity = await _context.Cases.FirstOrDefaultAsync(c => c.CaseId == caseId);

            if (caseEntity is null || caseEntity.Status == CaseStatus.Cloturee || caseEntity.Status == CaseStatus.Archivee)
            {
                continue;
            }

            caseEntity.Status = CaseStatus.Cloturee;
            caseEntity.ClosedAt = now;
            caseEntity.UpdatedAt = now;
        }

        await _context.SaveChangesAsync();
    }
}
