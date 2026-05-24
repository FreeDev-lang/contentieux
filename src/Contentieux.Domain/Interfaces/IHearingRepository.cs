using Contentieux.Domain.Entities;

namespace Contentieux.Domain.Interfaces;

public interface IHearingRepository : IRepository<Hearing>
{
    Task<IReadOnlyList<Hearing>> GetByCaseIdAsync(int caseId);
    Task<IReadOnlyList<Hearing>> GetByDateRangeAsync(DateTime from, DateTime to, int? directionId);
    Task<IReadOnlyList<Hearing>> GetUpcomingAsync(int days, int? directionId);
}
