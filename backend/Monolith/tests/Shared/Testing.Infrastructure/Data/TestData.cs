using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Core.Domain.Booster;
using Core.Domain.Customer;
using Core.Domain.Role;
using Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Testing.Infrastructure.Data;

public sealed class TestData
{
    private readonly AppDbContext _dbContext;
    
    public TestData(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SeedRolesAsync(CancellationToken cancellationToken = default)
    {
        var requiredRoles = Enum.GetValues<CommonAccountRole>();

        var existingRoles = await _dbContext.Roles
            .Select(r => r.Name)
            .ToListAsync(cancellationToken);

        var missingRoles = requiredRoles
            .Except(existingRoles)
            .Select(RoleEntity.Create)
            .ToList();

        await _dbContext.Roles.AddRangeAsync(missingRoles, cancellationToken);
    }

    public async Task<AccountEntity> CreateAccountAsync(CancellationToken cancellationToken = default)
    {
        var account = AccountEntity.Create();
        await _dbContext.Accounts.AddAsync(account, cancellationToken);
        return account;
    }

    public async Task<CustomerEntity> CreateCustomerAsync(
        string nickname = "TestCustomer",
        CancellationToken cancellationToken = default)
    {
        var account = await CreateAccountAsync(cancellationToken);
        var customer = CustomerEntity.Create(account.Id, Nickname.Create(nickname));
        await _dbContext.Customers.AddAsync(customer, cancellationToken);
        return customer;   
    }

    public async Task<BoosterEntity> CreateBoosterAsync(
        string nickname = "TestBooster",
        string discordNickname = "TestDiscordBooster",
        CancellationToken cancellationToken = default)
    {
        var account = await CreateAccountAsync(cancellationToken);
        var booster = BoosterEntity.Create(
            account.Id,
            Nickname.Create(nickname),
            DiscordNickname.Create(discordNickname)
        );
        await _dbContext.Boosters.AddAsync(booster, cancellationToken);
        return booster;
    }
}