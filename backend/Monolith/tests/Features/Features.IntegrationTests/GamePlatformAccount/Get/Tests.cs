using System.Net;
using System.Net.Http.Json;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.GamePlatformAccount.Get;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task User_can_list_owned_platform_accounts()
    {
        var user = await CreateUserAsync(Core.Domain.Account.CommonAccountRole.Customer, createCustomer: true);
        var platform = await CreateGamePlatformAsync();
        using var client = CreateClient(user);
        await client.PostAsJsonAsync("/api/v1/game-platform-account", new { gamePlatformId = platform.Id, platformAccountId = "player" });
        var result = await client.GetFromJsonAsync<PagedResponse>("/api/v1/game-platform-accounts?page=1&size=20");
        Assert.NotNull(result);
        Assert.Contains(result!.Items, x => x.PlatformAccountId == "player");
    }

    [Fact]
    public async Task Anonymous_user_cannot_list_platform_accounts()
    {
        using var client = CreateAnonymousClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/game-platform-accounts?page=1&size=20")).StatusCode);
    }

    private sealed record PagedResponse(IReadOnlyList<Item> Items);
    private sealed record Item(Guid Id, Guid GamePlatformId, string PlatformName, string PlatformAccountId);
}
