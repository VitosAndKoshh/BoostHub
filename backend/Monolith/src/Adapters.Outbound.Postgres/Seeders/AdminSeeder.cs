using Adapters.Outbound.Postgres.DbContext;
using Adapters.Outbound.Postgres.Options;
using Core.Application.Ports.Security;
using Core.Domain.Account;
using Core.Domain.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Adapters.Outbound.Postgres.Seeders;

public sealed class AdminSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AdminOptions _adminOptions;
    
    public AdminSeeder(
        AppDbContext dbContext,
        IPasswordHasher passwordHasher,
        IOptions<AdminOptions> adminOptions)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _adminOptions = adminOptions.Value;
    }

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var isExists = await _dbContext.Users
            .AnyAsync(x => x.Email == _adminOptions.Email, cancellationToken);
        
        if (isExists) return;
        
        var adminRole = await _dbContext.Roles
            .FirstOrDefaultAsync(x => x.Name == CommonAccountRole.Admin, cancellationToken);

        if (adminRole is null)
            throw new Exception("Admin role not found");
        
        var passwordHash = _passwordHasher.HashPassword(_adminOptions.Password);
        if (passwordHash.IsFailure)
            throw new Exception("Password hashing failed");
        
        var admin = UserEntity.Create(_adminOptions.Email, passwordHash.Value!);
        admin.AddRole(adminRole.Id);
        _dbContext.Users.Add(admin);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}