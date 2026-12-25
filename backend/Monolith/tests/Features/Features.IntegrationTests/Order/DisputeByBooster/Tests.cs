using System.Net;
using System.Net.Http.Json;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Core.Domain.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Order.DisputeByBooster;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Booster_dispute_exposes_initiator_persistence_defect()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        var scenario = await CreateOrderAsync(customer, booster);
        using var client = CreateClient(booster);
        var response = await client.PostAsJsonAsync($"/api/v1/booster/orders/{scenario.OrderId}/dispute", new { reason = "Customer is unavailable" });
        Assert.True(response.StatusCode == HttpStatusCode.InternalServerError, await response.Content.ReadAsStringAsync());
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.False(await db.OrderDisputes.AnyAsync(x => x.OrderId == scenario.OrderId));
        Assert.Equal(OrderStatus.InProgress, await db.Orders.Where(x => x.Id == scenario.OrderId).Select(x => x.Status).SingleAsync());
    }

    [Fact] public async Task Anonymous_booster_dispute_is_unauthorized() { using var c = CreateAnonymousClient(); Assert.Equal(HttpStatusCode.Unauthorized, (await c.PostAsJsonAsync($"/api/v1/booster/orders/{Guid.NewGuid()}/dispute", new { reason = "blocked" })).StatusCode); }
}
