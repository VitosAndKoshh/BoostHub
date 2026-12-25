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

namespace Features.IntegrationTests.Booster.Create;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task CreateBooster_WithValidRequest_ShouldCreateBoosterAndApplication()
    {
        // Arrange
        var user = await CreateUserAsync(CommonAccountRole.Customer);
        using var client = CreateClient(user);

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
        await using var assertionScope = Factory.Services.CreateAsyncScope();

        var assertionDb = assertionScope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var booster = await assertionDb.Boosters
            .SingleOrDefaultAsync(x => x.AccountId == user.AccountId);

        Assert.NotNull(booster);

        var application = await assertionDb.BoosterApplications
            .SingleOrDefaultAsync(x => x.BoosterId == booster.Id);

        Assert.NotNull(application);
        Assert.Equal(BoosterApplicationStatus.Pending, application.Status);

        var boosterRole = await assertionDb.Roles
            .SingleAsync(x => x.Name == CommonAccountRole.Booster);

        var hasBoosterRole = await assertionDb.UserRoles
            .AnyAsync(x =>
                x.UserId == user.UserId &&
                x.RoleId == boosterRole.Id);

        Assert.True(hasBoosterRole);
    }
}
