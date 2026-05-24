using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Repositories;

public class HearingRepository : Repository<Hearing>, IHearingRepository
{
    public HearingRepository(ContentieuxDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<Hearing>> GetByCaseIdAsync(int caseId)
    {
        return await DbSet
            .Include(h => h.Case)
            .Where(h => h.CaseId == caseId)
            .OrderBy(h => h.HearingDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Hearing>> GetByDateRangeAsync(DateTime from, DateTime to, int? directionId)
    {
        var query = DbSet
            .Include(h => h.Case)
            .Where(h => h.HearingDate >= from && h.HearingDate <= to);

        if (directionId.HasValue)
        {
            query = query.Where(h => h.Case.DirectionId == directionId.Value);
        }

        return await query
            .OrderBy(h => h.HearingDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Hearing>> GetUpcomingAsync(int days, int? directionId)
    {
        var from = DateTime.UtcNow;
        var to = from.AddDays(days);

        return await GetByDateRangeAsync(from, to, directionId);
    }
}
