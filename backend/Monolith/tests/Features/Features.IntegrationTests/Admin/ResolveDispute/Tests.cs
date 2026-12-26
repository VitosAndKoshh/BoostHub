using System.Net;
using System.Net.Http.Json;
using Core.Domain.Account;
using Core.Domain.Order;
using Adapters.Outbound.Postgres.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Admin.ResolveDispute;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Admin_can_resolve_dispute_as_completed()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        var scenario = await CreateOrderAsync(customer, booster);
        await CreateDisputeAsync(scenario);
        using var client = CreateClient(await CreateUserAsync(CommonAccountRole.Admin));
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync($"/api/v1/admin/order-disputes/{scenario.OrderId}/resolve", new { resolution = OrderDisputeResolution.CompleteOrder })).StatusCode);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(OrderStatus.Completed, await db.Orders.Where(x => x.Id == scenario.OrderId).Select(x => x.Status).SingleAsync());
        Assert.Equal(OrderDisputeStatus.Resolved, await db.OrderDisputes.Where(x => x.OrderId == scenario.OrderId).Select(x => x.Status).SingleAsync());
    }

    [Fact] public async Task Missing_order_dispute_is_not_found() { using var c = CreateClient(await CreateUserAsync(CommonAccountRole.Admin)); Assert.Equal(HttpStatusCode.NotFound, (await c.PostAsJsonAsync($"/api/v1/admin/order-disputes/{Guid.NewGuid()}/resolve", new { customerGetsRefund = true })).StatusCode); }
}
