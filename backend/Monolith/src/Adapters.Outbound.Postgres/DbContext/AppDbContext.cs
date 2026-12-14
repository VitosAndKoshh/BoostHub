using Core.Domain.Account;
using Core.Domain.Booster;
using Core.Domain.BoostRequest;
using Core.Domain.BoostSession;
using Core.Domain.Customer;
using Core.Domain.Game;
using Core.Domain.GameAccount;
using Core.Domain.GamePlatform;
using Core.Domain.Offer;
using Core.Domain.Order;
using Core.Domain.Payment;
using Core.Domain.Payout;
using Core.Domain.RatingUnit;
using Core.Domain.Role;
using Core.Domain.User;
using Core.Domain.Wallet;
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
