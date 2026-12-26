using System.Net;
using System.Net.Http.Json;
using Core.Domain.Account;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.Game.Get;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Public_catalog_endpoints_return_persisted_items()
    {
        var unit = await CreateRatingUnitAsync();
        await CreateGameAsync(unit.Id);
        using var anonymous = CreateAnonymousClient();

        var games = await anonymous.GetFromJsonAsync<PagedResponse>("/api/v1/games?page=1&size=20");
        Assert.NotNull(games);
        Assert.Contains(games!.Items, x => x.Name == "Test Game");
    }

    private sealed record PagedResponse(IReadOnlyList<Item> Items, int TotalCount, int Page, int Size);
    private sealed record Item(Guid Id, string Name, string? Unit = null, string? Code = null);
}
