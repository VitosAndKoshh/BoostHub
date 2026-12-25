using System.Net;
using Core.Domain.Account;
using Core.Domain.Order;
using System.Net.Http.Json;
using System.Text.Json;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Admin.GetDisputes;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Admin_can_retrieve_a_persisted_dispute()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        var scenario = await CreateOrderAsync(customer, booster);
        var dispute = await CreateDisputeAsync(scenario, "Missing deliverable");
        using var client = CreateClient(await CreateUserAsync(CommonAccountRole.Admin));
        var response = await client.GetFromJsonAsync<PagedResponse>("/api/v1/admin/order-disputes?page=1&size=20");
        Assert.Contains(response!.Items, x => x.DisputeId == dispute.Id && x.OrderId == scenario.OrderId && x.Reason == "Missing deliverable");
    }

    [Fact] public async Task Admin_can_list_disputes() { using var c = CreateClient(await CreateUserAsync(CommonAccountRole.Admin)); Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/v1/admin/order-disputes?page=1&size=20")).StatusCode); }

    private sealed record PagedResponse(IReadOnlyList<Item> Items);
    private sealed record Item(Guid DisputeId, Guid OrderId, string Reason);
}
