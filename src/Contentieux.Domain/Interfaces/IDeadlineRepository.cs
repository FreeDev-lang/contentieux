using Contentieux.Domain.Entities;

namespace Contentieux.Domain.Interfaces;

public interface IDeadlineRepository : IRepository<Deadline>
{
    Task<IReadOnlyList<Deadline>> GetActiveDeadlinesAsync(int? directionId);
    Task<IReadOnlyList<Deadline>> GetExpiringBeforeDateAsync(DateTime date);
}
