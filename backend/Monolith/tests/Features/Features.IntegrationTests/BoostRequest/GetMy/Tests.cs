using System.Net.Http.Json;
using Core.Domain.Account;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.BoostRequest.GetMy;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Customer_can_list_own_boost_requests()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var unit = await CreateRatingUnitAsync();
        var game = await CreateGameAsync(unit.Id);
        var request = await CreateBoostRequestAsync(customer, game.Id, unit.Id);
        using var client = CreateClient(customer);
        var result = await client.GetFromJsonAsync<PagedResponse>("/api/v1/customers/boost-requests?page=1&size=20");
        Assert.Contains(result!.Items, x => x.Id == request.Id);
    }

    private sealed record PagedResponse(IReadOnlyList<Item> Items);
    private sealed record Item(Guid Id);
}
