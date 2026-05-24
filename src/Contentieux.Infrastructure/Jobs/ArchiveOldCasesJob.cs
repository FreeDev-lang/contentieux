using Contentieux.Domain.Enums;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Jobs;

public class ArchiveOldCasesJob
{
    private readonly ContentieuxDbContext _context;

    public ArchiveOldCasesJob(ContentieuxDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync()
    {
        var cutoff = DateTime.UtcNow.AddYears(-5);
        var now = DateTime.UtcNow;

        var cases = await _context.Cases
            .Where(c => c.Status == CaseStatus.Cloturee && c.ClosedAt != null && c.ClosedAt < cutoff)
            .ToListAsync();

        foreach (var caseEntity in cases)
        {
            caseEntity.Status = CaseStatus.Archivee;
            caseEntity.ArchivedAt = now;
            caseEntity.UpdatedAt = now;
        }

        await _context.SaveChangesAsync();
    }
}
