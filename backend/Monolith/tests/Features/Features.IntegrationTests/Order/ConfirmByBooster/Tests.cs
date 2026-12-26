using System.Net;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Core.Domain.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Order.ConfirmByBooster;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Booster_can_confirm_order_and_order_completes_after_both_confirmations()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        var scenario = await CreateOrderAsync(customer, booster);
        using var customerClient = CreateClient(customer);
        using var boosterClient = CreateClient(booster);
        Assert.Equal(HttpStatusCode.OK, (await boosterClient.PostAsync($"/api/v1/booster/orders/{scenario.OrderId}/confirm", null)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await customerClient.PostAsync($"/api/v1/customer/orders/{scenario.OrderId}/confirm", null)).StatusCode);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(OrderStatus.Completed, await db.Orders.Where(x => x.Id == scenario.OrderId).Select(x => x.Status).SingleAsync());
    }

    [Fact] public async Task Anonymous_booster_confirmation_is_unauthorized() { using var c = CreateAnonymousClient(); Assert.Equal(HttpStatusCode.Unauthorized, (await c.PostAsync($"/api/v1/booster/orders/{Guid.NewGuid()}/confirm", null)).StatusCode); }
}
