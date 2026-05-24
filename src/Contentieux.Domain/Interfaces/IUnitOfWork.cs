namespace Contentieux.Domain.Interfaces;

public interface IUnitOfWork
{
    ICaseRepository Cases { get; }
    IHearingRepository Hearings { get; }
    IDeadlineRepository Deadlines { get; }
    INotificationRepository Notifications { get; }
    IRepository<T> Repository<T>() where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
