using System.Net;
using System.Net.Http.Json;
using Core.Domain.Account;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.Wallet.GetMyBalance;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Customer_can_read_initial_wallet_balance()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        using var client = CreateClient(customer);
        var response = await client.GetAsync("/api/v1/wallet/my");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, (await response.Content.ReadFromJsonAsync<Item>())!.Balance);
    }

    private sealed record Item(decimal Balance);
}
