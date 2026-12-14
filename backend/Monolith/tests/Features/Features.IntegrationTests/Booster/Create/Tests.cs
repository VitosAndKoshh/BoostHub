using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Core.Domain.Account;
using Core.Domain.Booster;
using Core.Domain.User;
using Testing.Infrastructure.Database;
using Testing.Infrastructure.Web;

namespace Features.IntegrationTests.Booster.Create;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync()
        => fixture.ResetDatabaseAsync();

    public Task DisposeAsync()
        => Task.CompletedTask;
    
    [Fact]
    public async Task CreateBooster_WithValidRequest_ShouldCreateBoosterAndApplication()
    {
        // Arrange
        using var factory = new BoostHubApiFactory(fixture.ConnectionString);
        using var client = factory.CreateClient();

        Guid userId;
        Guid accountId;
        
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = UserEntity.Create(
                $"user-{Guid.NewGuid()}@boosthub.test",
                "integration-test-password-hash");

            userId = user.Id;

            var account = AccountEntity.Create();
            accountId = account.Id;

            var identity = AccountIdentityEntity.Create(
                accountId,
                IdentityProvider.Local,
                userId.ToString());

            account.AddIdentity(identity);

            dbContext.Users.Add(user);
            dbContext.Accounts.Add(account);

            await dbContext.SaveChangesAsync();
        }

        client.DefaultRequestHeaders.Add(
            TestAuthHandler.UserIdHeader,
            userId.ToString());

        var request = new
        {
            Nickname = "IntegrationBooster",
            DiscordNickname = "integration_test"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/v1/booster",
            request);

        // Assert: HTTP response
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Assert: database state
        await using var assertionScope = factory.Services.CreateAsyncScope();

        var assertionDb = assertionScope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var booster = await assertionDb.Boosters
            .SingleOrDefaultAsync(x => x.AccountId == accountId);

        Assert.NotNull(booster);

        var application = await assertionDb.BoosterApplications
            .SingleOrDefaultAsync(x => x.BoosterId == booster.Id);

        Assert.NotNull(application);
        Assert.Equal(BoosterApplicationStatus.Pending, application.Status);

        var boosterRole = await assertionDb.Roles
            .SingleAsync(x => x.Name == AccountRole.Booster);

        var hasBoosterRole = await assertionDb.UserRoles
            .AnyAsync(x =>
                x.UserId == userId &&
                x.RoleId == boosterRole.Id);

        Assert.True(hasBoosterRole);
    }
}