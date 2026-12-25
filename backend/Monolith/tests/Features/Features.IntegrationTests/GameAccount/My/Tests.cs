using System.Net.Http.Json;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.GameAccount.My;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task User_can_list_owned_game_accounts()
    {
        var user = await CreateUserAsync(Core.Domain.Account.CommonAccountRole.Customer, createCustomer: true);
        var platform = await CreateGamePlatformAsync();
        var unit = await CreateRatingUnitAsync();
        var game = await CreateGameAsync(unit.Id);
        using var client = CreateClient(user);
        await client.PostAsJsonAsync("/api/v1/game-platform-account", new { gamePlatformId = platform.Id, platformAccountId = "player" });
        var platforms = await client.GetFromJsonAsync<PlatformList>("/api/v1/game-platform-accounts?page=1&size=20");
        await client.PostAsJsonAsync("/api/v1/game-account", new { platformAccountId = platforms!.Items[0].Id, gameId = game.Id, rating = 3 });
        var result = await client.GetFromJsonAsync<GameList>("/api/v1/game-account/my?page=1&size=20");
        Assert.Contains(result!.Items, x => x.GameId == game.Id);
    }

    private sealed record PlatformList(IReadOnlyList<Platform> Items);
    private sealed record Platform(Guid Id);
    private sealed record GameList(IReadOnlyList<Game> Items);
    private sealed record Game(Guid Id, Guid GameId, string GameName, int RatingValue, string RatingUnit);
}
