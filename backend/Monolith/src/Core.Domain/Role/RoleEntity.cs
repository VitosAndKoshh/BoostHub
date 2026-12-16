using Core.Domain.Abstractions;
using Core.Domain.Account;

namespace Core.Domain.Role;

public sealed class RoleEntity : AggregateRootBase<Guid>
{
    // For EF Core
    private RoleEntity(){}
    private RoleEntity(AccountRole name)
    {
        Name = name;
    }
    
    public AccountRole Name { get; private set; }

    public static RoleEntity Create(AccountRole name)
    {
        return new RoleEntity(name);
    }
}