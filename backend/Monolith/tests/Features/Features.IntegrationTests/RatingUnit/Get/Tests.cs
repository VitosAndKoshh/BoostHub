using System.Net.Http.Json;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.RatingUnit.Get;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Anonymous_user_can_list_rating_units()
    {
        await CreateRatingUnitAsync();
        using var client = CreateAnonymousClient();
        var result = await client.GetFromJsonAsync<PagedResponse>("/api/v1/rating-unit?page=1&size=20");
        Assert.NotNull(result);
        Assert.Contains(result!.Items, x => x.Unit == "MMR");
    }

    private sealed record PagedResponse(IReadOnlyList<Item> Items);
    private sealed record Item(Guid Id, string Unit);
}
