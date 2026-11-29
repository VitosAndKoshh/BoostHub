using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.DbContext;

public sealed class AppDbContext :  Microsoft.EntityFrameworkCore.DbContext
{
    public AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<AccountEntity> Accounts => Set<AccountEntity>();
    public DbSet<AccountIdentityEntity> AccountIdentities => Set<AccountIdentityEntity>();
    public DbSet<BoostRequestEntity> BoostRequests => Set<BoostRequestEntity>();
    public DbSet<BoostSnapshotEntity> BoostSnapshots => Set<BoostSnapshotEntity>();
    public DbSet<BoosterEntity> Boosters => Set<BoosterEntity>();
    public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();
    public DbSet<GameEntity> Games => Set<GameEntity>();
    public DbSet<GameAccountEntity> GameAccounts => Set<GameAccountEntity>();
    public DbSet<GamePlatformAccountEntity> GamePlatformAccounts => Set<GamePlatformAccountEntity>();
    public DbSet<GamePlatformEntity> GamePlatforms => Set<GamePlatformEntity>();
    public DbSet<RatingUnitEntity> RatingUnits => Set<RatingUnitEntity>();
    public DbSet<BoosterApplicationEntity> BoosterApplications => Set<BoosterApplicationEntity>();
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<OfferEntity> Offers => Set<OfferEntity>();
    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderConfirmationEntity> OrderConfirmations => Set<OrderConfirmationEntity>();
    public DbSet<OrderDisputeEntity> OrderDisputes => Set<OrderDisputeEntity>();
    public DbSet<RoleEntity> Roles => Set<RoleEntity>();
    public DbSet<UserRoleEntity> UserRoles => Set<UserRoleEntity>();
    public DbSet<PaymentEntity> Payments => Set<PaymentEntity>();
    public DbSet<PayoutEntity> Payouts => Set<PayoutEntity>();
    public DbSet<WalletEntity> Wallets => Set<WalletEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
