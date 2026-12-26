using System.Net;
using System.Net.Http.Json;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.GamePlatform.Get;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Authenticated_user_can_list_game_platforms()
    {
        var user = await CreateUserAsync(Core.Domain.Account.CommonAccountRole.Customer, createCustomer: true);
        await CreateGamePlatformAsync();
        using var client = CreateClient(user);
        var result = await client.GetFromJsonAsync<PagedResponse>("/api/v1/game-platforms?page=1&size=20");
        Assert.NotNull(result);
        Assert.Contains(result!.Items, x => x.Name == "Steam");
    }

    [Fact]
    public async Task Anonymous_user_cannot_list_game_platforms()
    {
        using var client = CreateAnonymousClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/game-platforms?page=1&size=20")).StatusCode);
    }

    private sealed record PagedResponse(IReadOnlyList<Item> Items);
    private sealed record Item(Guid Id, string Name, string Code);
}
