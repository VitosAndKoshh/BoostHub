using Core.Abstractions.AggregateRoot;
using Core.Abstractions.Events;

namespace Core.Domain.Abstractions;

public abstract class AggregateRootBase<TId> : EntityBase<TId>, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}