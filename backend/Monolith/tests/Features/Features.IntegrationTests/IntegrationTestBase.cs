using System.Net.Http.Headers;
using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Security;
using Core.Domain.Account;
using Core.Domain.Booster;
using Core.Domain.BoostRequest;
using Core.Domain.Customer;
using Core.Domain.Game;
using Core.Domain.GamePlatform;
using Core.Domain.Offer;
using Core.Domain.Order;
using Core.Domain.ValueObjects.Rating;
using Core.Domain.RatingUnit;
using Core.Domain.User;
using Core.Domain.ValueObjects;
using Core.Domain.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;
using Testing.Infrastructure.Web;

namespace Features.IntegrationTests;

public abstract class IntegrationTestBase(PostgresFixture fixture) : IAsyncLifetime
{
    protected PostgresFixture Fixture { get; } = fixture;
    protected BoostHubApiFactory Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await Fixture.ResetDatabaseAsync();
        Factory = new BoostHubApiFactory(Fixture.ConnectionString);
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
    }

    protected HttpClient CreateClient(TestUser user)
    {
        var client = Factory.CreateClient();
        var jwtProvider = Factory.Services.GetRequiredService<IJwtProvider>();
        var token = jwtProvider.Generate(user.UserId, user.Roles);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    protected HttpClient CreateAnonymousClient() => Factory.CreateClient();

    protected async Task<TestUser> CreateUserAsync(
        CommonAccountRole role,
        bool createCustomer = false,
        bool createBooster = false)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var user = UserEntity.Create($"{Guid.NewGuid()}@boosthub.test", "password-hash");
        var account = AccountEntity.Create();
        account.AddIdentity(AccountIdentityEntity.Create(
            account.Id,
            IdentityProvider.Local,
            user.Id.ToString()));

        var roleEntity = await dbContext.Roles.SingleAsync(x => x.Name == role);
        user.AddRole(roleEntity.Id);

        CustomerEntity? customer = null;
        BoosterEntity? booster = null;

        if (createCustomer)
        {
            customer = CustomerEntity.Create(account.Id, Nickname.Create("Test Customer"));
            dbContext.Customers.Add(customer);
            dbContext.Wallets.Add(WalletEntity.Create(account.Id));
        }

        if (createBooster)
        {
            booster = BoosterEntity.Create(
                account.Id,
                Nickname.Create("Test Booster"),
                DiscordNickname.Create("test_discord"));
            dbContext.Boosters.Add(booster);
        }

        dbContext.Users.Add(user);
        dbContext.Accounts.Add(account);
        await dbContext.SaveChangesAsync();

        return new TestUser(user.Id, account.Id, role, customer?.Id, booster?.Id);
    }

    protected async Task<T> ReadDatabaseAsync<T>(Func<AppDbContext, Task<T>> operation)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await operation(dbContext);
    }

    protected async Task<RatingUnitEntity> CreateRatingUnitAsync(string name = "MMR")
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var ratingUnit = RatingUnitEntity.Create(name);
        dbContext.RatingUnits.Add(ratingUnit);
        await dbContext.SaveChangesAsync();
        return ratingUnit;
    }

    protected async Task<GamePlatformEntity> CreateGamePlatformAsync(
        string name = "Steam",
        string code = "steam")
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var platform = GamePlatformEntity.Create(name, code);
        dbContext.GamePlatforms.Add(platform);
        await dbContext.SaveChangesAsync();
        return platform;
    }

    protected async Task<GameEntity> CreateGameAsync(
        Guid unitId,
        string code = "game",
        string name = "Test Game")
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var game = GameEntity.Create(code, name, unitId);
        dbContext.Games.Add(game);
        await dbContext.SaveChangesAsync();
        return game;
    }

    protected async Task<BoostRequestEntity> CreateBoostRequestAsync(
        TestUser customer,
        Guid gameId,
        Guid unitId)
    {
        if (customer.CustomerId is null)
            throw new ArgumentException("The test user must have a customer profile", nameof(customer));

        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var request = BoostRequestEntity.Create(
            customer.CustomerId.Value,
            gameId,
            RatingRange.Create(
                RatingValue.Create(1, unitId),
                RatingValue.Create(5, unitId)),
            Price.Create(10),
            "Test boost request",
            MaxCompletionDuration.Create(TimeSpan.FromHours(2)));
        dbContext.BoostRequests.Add(request);
        await dbContext.SaveChangesAsync();
        return request;
    }

    protected async Task<OfferEntity> CreateOfferAsync(
        Guid boostRequestId,
        Guid boosterId)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var offer = OfferEntity.Create(
            boostRequestId,
            boosterId,
            Price.Create(12),
            "Test offer",
            MaxCompletionDuration.Create(TimeSpan.FromHours(3)));
        dbContext.Offers.Add(offer);
        await dbContext.SaveChangesAsync();
        return offer;
    }

    protected async Task<TestUser> CreateApprovedBoosterAsync()
    {
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var application = BoosterApplicationEntity.Create(booster.BoosterId!.Value);
        application.Approve(booster.UserId);
        dbContext.BoosterApplications.Add(application);
        await dbContext.SaveChangesAsync();
        return booster;
    }

    protected async Task<OfferScenario> CreateOfferScenarioAsync()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var booster = await CreateApprovedBoosterAsync();
        var unit = await CreateRatingUnitAsync("Offer Rating");
        var game = await CreateGameAsync(unit.Id, "offer-game", "Offer Game");
        var request = await CreateBoostRequestAsync(customer, game.Id, unit.Id);
        var offer = await CreateOfferAsync(request.Id, booster.BoosterId!.Value);
        return new OfferScenario(customer, booster, request, offer);
    }

    protected async Task<OrderScenario> CreateOrderAsync(
        TestUser customer,
        TestUser booster)
    {
        if (customer.CustomerId is null || booster.BoosterId is null)
            throw new ArgumentException("Both test users must have the required profiles");

        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var ratingUnit = RatingUnitEntity.Create("Order Rating");
        var game = GameEntity.Create("order-game", "Order Game", ratingUnit.Id);
        var boostRequest = BoostRequestEntity.Create(
            customer.CustomerId.Value,
            game.Id,
            RatingRange.Create(
                RatingValue.Create(1, ratingUnit.Id),
                RatingValue.Create(5, ratingUnit.Id)),
            Price.Create(20),
            "Order request",
            MaxCompletionDuration.Create(TimeSpan.FromHours(2)));
        var offer = OfferEntity.Create(
            boostRequest.Id,
            booster.BoosterId.Value,
            Price.Create(20),
            "Order offer",
            MaxCompletionDuration.Create(TimeSpan.FromHours(2)));
        var order = OrderEntity.Create(
            offer.Id,
            customer.CustomerId.Value,
            booster.BoosterId.Value,
            offer.Price,
            offer.MaxCompletionDuration);
        var confirmation = OrderConfirmationEntity.Create(order.Id);
        dbContext.RatingUnits.Add(ratingUnit);
        dbContext.Games.Add(game);
        dbContext.BoostRequests.Add(boostRequest);
        dbContext.Offers.Add(offer);
        dbContext.Orders.Add(order);
        dbContext.OrderConfirmations.Add(confirmation);
        await dbContext.SaveChangesAsync();
        return new OrderScenario(order.Id, customer, booster, confirmation);
    }

    protected async Task<OrderDisputeEntity> CreateDisputeAsync(
        OrderScenario scenario,
        string reason = "Test dispute")
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var order = await dbContext.Orders.SingleAsync(x => x.Id == scenario.OrderId);
        order.RaiseDispute();
        var dispute = OrderDisputeEntity.Create(order.Id, scenario.Customer.AccountId, reason);
        dbContext.OrderDisputes.Add(dispute);
        await dbContext.SaveChangesAsync();
        return dispute;
    }
}

public sealed record TestUser(
    Guid UserId,
    Guid AccountId,
    CommonAccountRole Role,
    Guid? CustomerId = null,
    Guid? BoosterId = null)
{
    public IReadOnlyCollection<CommonAccountRole> Roles => [Role];
}

public sealed record OrderScenario(
    Guid OrderId,
    TestUser Customer,
    TestUser Booster,
    Core.Domain.Order.OrderConfirmationEntity Confirmation);

public sealed record OfferScenario(
    TestUser Customer,
    TestUser Booster,
    BoostRequestEntity BoostRequest,
    OfferEntity Offer);
