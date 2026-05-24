using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Repositories;

public class DeadlineRepository : Repository<Deadline>, IDeadlineRepository
{
    public DeadlineRepository(ContentieuxDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<Deadline>> GetActiveDeadlinesAsync(int? directionId)
    {
        var query = DbSet
            .Include(d => d.Case)
            .Where(d => d.Status == DeadlineStatus.Actif);

        if (directionId.HasValue)
        {
            query = query.Where(d => d.Case.DirectionId == directionId.Value);
        }

        return await query
            .OrderBy(d => d.EndDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Deadline>> GetExpiringBeforeDateAsync(DateTime date)
    {
        return await DbSet
            .Include(d => d.Case)
            .Where(d => d.Status == DeadlineStatus.Actif && d.EndDate <= date)
            .OrderBy(d => d.EndDate)
            .ToListAsync();
    }
}
