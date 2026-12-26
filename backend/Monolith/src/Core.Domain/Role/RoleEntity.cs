using Core.Domain.Abstractions;
using Core.Domain.Account;

namespace Core.Domain.Role;

public sealed class RoleEntity : AggregateRootBase<Guid>
{
    // For EF Core
    private RoleEntity(){}
    private RoleEntity(CommonAccountRole name)
    {
        Name = name;
    }
    
    public CommonAccountRole Name { get; private set; }

    public static RoleEntity Create(CommonAccountRole name)
    {
        return new RoleEntity(name);
    }
}