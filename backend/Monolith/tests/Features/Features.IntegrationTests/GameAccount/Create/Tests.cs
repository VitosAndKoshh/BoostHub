using System.Net;
using System.Net.Http.Json;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.GameAccount.Create;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Customer_can_create_a_game_account()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var platform = await CreateGamePlatformAsync();
        var unit = await CreateRatingUnitAsync();
        var game = await CreateGameAsync(unit.Id);
        using var client = CreateClient(customer);

        var platformAccountResponse = await client.PostAsJsonAsync("/api/v1/game-platform-account", new
        {
            gamePlatformId = platform.Id,
            platformAccountId = "steam-player"
        });
        Assert.Equal(HttpStatusCode.OK, platformAccountResponse.StatusCode);

        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var platformAccountId = await db.GamePlatformAccounts
            .Where(x => x.AccountId == customer.AccountId)
            .Select(x => x.Id)
            .SingleAsync();

        var gameAccountResponse = await client.PostAsJsonAsync("/api/v1/game-account", new
        {
            platformAccountId,
            gameId = game.Id,
            rating = 3
        });
        Assert.Equal(HttpStatusCode.OK, gameAccountResponse.StatusCode);

        var mine = await client.GetFromJsonAsync<GameAccountList>("/api/v1/game-account/my?page=1&size=20");
        Assert.NotNull(mine);
        Assert.Contains(mine!.Items, x => x.GameId == game.Id && x.RatingValue == 3);
    }

    [Fact]
    public async Task Empty_game_account_identifiers_are_rejected()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        using var client = CreateClient(customer);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/v1/game-account", new { platformAccountId = Guid.Empty, gameId = Guid.Empty, rating = 3 })).StatusCode);
    }

    private sealed record GameAccountList(IReadOnlyList<GameAccountItem> Items);
    private sealed record GameAccountItem(Guid Id, Guid GameId, string GameName, int RatingValue, string RatingUnit);
}
