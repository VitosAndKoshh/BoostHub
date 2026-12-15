using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence;

namespace Adapters.Outbound.Postgres.UnitOfWork;

public class UnitOfWorkBase : IUnitOfWork
{
    private readonly AppDbContext _dbContext;
    //private readonly IDomainEventDispatcher _domainEventDispatcher;
    
    public UnitOfWorkBase(
        AppDbContext dbContext
        //IDomainEventDispatcher domainEventDispatcher
        )
    {
        _dbContext = dbContext;
        //_domainEventDispatcher = domainEventDispatcher;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        //await DispatchDomainEventsAsync(cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
    
    // private async Task DispatchDomainEventsAsync(
    //     CancellationToken cancellationToken)
    // {
    //     var aggregates = _dbContext.ChangeTracker
    //         .Entries<IAggregateRoot>()
    //         .Select(x => x.Entity)
    //         .Where(x => x.DomainEvents.Count > 0)
    //         .ToList();
    //
    //     var domainEvents = aggregates
    //         .SelectMany(x => x.DomainEvents)
    //         .ToList();
    //
    //     await _domainEventDispatcher.DispatchAsync(
    //         domainEvents,
    //         cancellationToken);
    //
    //     foreach (var aggregate in aggregates)
    //     {
    //         aggregate.ClearDomainEvents();
    //     }
    // }
}