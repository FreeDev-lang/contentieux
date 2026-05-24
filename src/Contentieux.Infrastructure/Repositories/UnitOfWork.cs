using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace Contentieux.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ContentieuxDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();
    private IDbContextTransaction? _transaction;

    private ICaseRepository? _cases;
    private IHearingRepository? _hearings;
    private IDeadlineRepository? _deadlines;
    private INotificationRepository? _notifications;

    public UnitOfWork(ContentieuxDbContext context)
    {
        _context = context;
    }

    public ICaseRepository Cases => _cases ??= new CaseRepository(_context);

    public IHearingRepository Hearings => _hearings ??= new HearingRepository(_context);

    public IDeadlineRepository Deadlines => _deadlines ??= new DeadlineRepository(_context);

    public INotificationRepository Notifications => _notifications ??= new NotificationRepository(_context);

    public IRepository<T> Repository<T>() where T : class
    {
        var type = typeof(T);

        if (_repositories.TryGetValue(type, out var repository))
        {
            return (IRepository<T>)repository;
        }

        var newRepository = new Repository<T>(_context);
        _repositories[type] = newRepository;
        return newRepository;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.CommitAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
