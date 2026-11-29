using Core.Domain.Enums;
using Core.Domain.Errors.Account;
using Core.Domain.Errors.Customer;
using Core.Domain.Exceptions;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

public sealed class CustomerEntity : EntityBase<Guid>
{
    // For EF Core
    private CustomerEntity()
    {
        Nickname = null!;
    }

    private CustomerEntity(Guid accountId, Nickname nickname)
    {
        AccountId = accountId;
        Nickname = nickname;      
        Status = EntityStatus.Active;
        StatusChangedAt = DateTimeOffset.UtcNow;
        CreatedAt = DateTimeOffset.UtcNow;
    }
    
    public Guid AccountId { get; init; }
    public Nickname Nickname { get; private set; }   
    public EntityStatus Status { get; private set; }
    public DateTimeOffset StatusChangedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; init; }

    public static CustomerEntity Create(Guid accountId, Nickname nickname)
    {
        if (accountId == Guid.Empty)
            throw new DomainException(CustomerErrors.InvalidAccountId);
        
        if (nickname is null)
            throw new DomainException(AccountErrors.InvalidNickname);
        
        return new CustomerEntity(accountId, nickname);
    }

    public void Suspend()
    {
        EnsureStatus(EntityStatus.Active);
        ChangeStatus(EntityStatus.Suspended);
    }

    public void Unsuspend()
    {
        EnsureStatus(EntityStatus.Suspended);
        ChangeStatus(EntityStatus.Active);
    }

    public void Ban()
    {
        EnsureStatus(EntityStatus.Active);
        ChangeStatus(EntityStatus.Banned);
    }

    public void Unban()
    {
        EnsureStatus(EntityStatus.Banned);
        ChangeStatus(EntityStatus.Active);
    }

    public void Deactivate()
    {
        EnsureStatus(EntityStatus.Active);
        ChangeStatus(EntityStatus.Deactivated);
    }

    public void Restore()
    {
        EnsureStatus(EntityStatus.Deactivated);
        ChangeStatus(EntityStatus.Active);
    }

    private void ChangeStatus(EntityStatus status)
    {
        Status = status;
        StatusChangedAt = DateTimeOffset.UtcNow;
    }

    private void EnsureStatus(EntityStatus allowedStatus)
    {
        if (Status != allowedStatus)
            throw new DomainException(CustomerErrors.InvalidStatusTransition);
    }
}
