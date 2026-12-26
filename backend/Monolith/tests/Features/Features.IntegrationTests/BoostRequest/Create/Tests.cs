using System.Net;
using System.Net.Http.Json;
using Core.Domain.Account;
using Core.Domain.BoostRequest;
using Microsoft.EntityFrameworkCore;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.BoostRequest.Create;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Customer_can_create_a_boost_request()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var unit = await CreateRatingUnitAsync();
        var game = await CreateGameAsync(unit.Id);
        using var client = CreateClient(customer);

        var response = await client.PostAsJsonAsync("/api/v1/customers/boost-request", new
        {
            gameId = game.Id,
            amount = 25,
            currentRating = 1,
            targetRating = 4,
            description = "Reach the target rank",
            maxCompletionDurationHours = 4
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var persisted = await ReadDatabaseAsync(db => db.BoostRequests
            .SingleAsync(x => x.CustomerId == customer.CustomerId && x.GameId == game.Id));
        Assert.Equal(25, persisted.Price.Amount);
        Assert.Equal("Reach the target rank", persisted.Description);
        Assert.Equal(BoostRequestStatus.Open, persisted.Status);
    }

    [Fact]
    public async Task Missing_game_does_not_create_boost_request()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        using var client = CreateClient(customer);
        var response = await client.PostAsJsonAsync("/api/v1/customers/boost-request", new
        {
            gameId = Guid.NewGuid(), amount = 25, currentRating = 1, targetRating = 4,
            description = "Missing game", maxCompletionDurationHours = 4
        });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.False(await ReadDatabaseAsync(db => db.BoostRequests.AnyAsync(x => x.CustomerId == customer.CustomerId)));
    }
}
