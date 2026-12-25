using System.Net;
using System.Net.Http.Json;
using Core.Domain.Account;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.BoostRequest.Get;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Authenticated_user_can_list_boost_requests()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var unit = await CreateRatingUnitAsync();
        var game = await CreateGameAsync(unit.Id);
        var request = await CreateBoostRequestAsync(customer, game.Id, unit.Id);
        using var client = CreateClient(customer);
        var result = await client.GetFromJsonAsync<PagedResponse>("/api/v1/boost-requests?page=1&size=20");
        Assert.Contains(result!.Items, x => x.Id == request.Id);
    }

    [Fact]
    public async Task Anonymous_user_cannot_list_boost_requests()
    {
        using var client = CreateAnonymousClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/boost-requests?page=1&size=20")).StatusCode);
    }

    private sealed record PagedResponse(IReadOnlyList<Item> Items);
    private sealed record Item(Guid Id, Guid CustomerId, Guid GameId);
}
