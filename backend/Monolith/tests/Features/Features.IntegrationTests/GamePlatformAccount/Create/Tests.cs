using System.Net;
using System.Net.Http.Json;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.GamePlatformAccount.Create;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Customer_can_add_one_platform_account()
    {
        var user = await CreateUserAsync(Core.Domain.Account.CommonAccountRole.Customer, createCustomer: true);
        var platform = await CreateGamePlatformAsync();
        using var client = CreateClient(user);
        var request = new { gamePlatformId = platform.Id, platformAccountId = "player" };
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/v1/game-platform-account", request)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/v1/game-platform-account", request)).StatusCode);
    }

    [Fact]
    public async Task Empty_platform_account_id_is_rejected()
    {
        var user = await CreateUserAsync(Core.Domain.Account.CommonAccountRole.Customer, createCustomer: true);
        var platform = await CreateGamePlatformAsync();
        using var client = CreateClient(user);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/v1/game-platform-account", new { gamePlatformId = platform.Id, platformAccountId = "" })).StatusCode);
    }
}
