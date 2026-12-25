using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Core.Domain.Role;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Seeders;

public sealed class RoleSeeder
{
    private readonly AppDbContext _dbContext;
    
    public RoleSeeder(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var isNotEmpty = await _dbContext.Roles.AnyAsync(cancellationToken);
        if (isNotEmpty) return;
        List<RoleEntity> roles =
        [
            RoleEntity.Create(CommonAccountRole.Customer),
            RoleEntity.Create(CommonAccountRole.Booster),
            RoleEntity.Create(CommonAccountRole.Admin)
        ];
        await _dbContext.Roles.AddRangeAsync(roles, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}