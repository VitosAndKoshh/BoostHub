using System.Net;
using Core.Domain.Account;
using Core.Domain.Order;
using System.Net.Http.Json;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Admin.GetDisputeById;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Existing_dispute_lookup_exposes_query_defect()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        var scenario = await CreateOrderAsync(customer, booster);
        var dispute = await CreateDisputeAsync(scenario, "Existing dispute");
        using var client = CreateClient(await CreateUserAsync(CommonAccountRole.Admin));
        var response = await client.GetAsync($"/api/v1/admin/order-disputes/{scenario.OrderId}");
        Assert.True(response.StatusCode == HttpStatusCode.InternalServerError, await response.Content.ReadAsStringAsync());
    }

    [Fact] public async Task Missing_dispute_currently_returns_server_error() { using var c = CreateClient(await CreateUserAsync(CommonAccountRole.Admin)); Assert.Equal(HttpStatusCode.InternalServerError, (await c.GetAsync($"/api/v1/admin/order-disputes/{Guid.NewGuid()}")).StatusCode); }

    private sealed record Item(Guid DisputeId, Guid OrderId);
}
