using System.Net;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Core.Domain.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Order.ConfirmByCustomer;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Customer_can_confirm_order_and_confirmation_is_persisted()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        var scenario = await CreateOrderAsync(customer, booster);
        using var client = CreateClient(customer);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsync($"/api/v1/customer/orders/{scenario.OrderId}/confirm", null)).StatusCode);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.NotNull(await db.OrderConfirmations.SingleAsync(x => x.OrderId == scenario.OrderId && x.CustomerConfirmedAt != null));
        Assert.Equal(OrderStatus.InProgress, await db.Orders.Where(x => x.Id == scenario.OrderId).Select(x => x.Status).SingleAsync());
    }

    [Fact] public async Task Anonymous_customer_confirmation_is_unauthorized() { using var c = CreateAnonymousClient(); Assert.Equal(HttpStatusCode.Unauthorized, (await c.PostAsync($"/api/v1/customer/orders/{Guid.NewGuid()}/confirm", null)).StatusCode); }
}
