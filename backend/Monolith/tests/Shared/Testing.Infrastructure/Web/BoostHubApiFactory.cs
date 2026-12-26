using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Testing.Infrastructure.Web;

public sealed class BoostHubApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public BoostHubApiFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "appsettings.Testing.json");

        builder.ConfigureHostConfiguration(configuration =>
        {
            configuration.AddJsonFile(
                path,
                optional: false,
                reloadOnChange: false);

            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    [HostDefaults.EnvironmentKey] = "Testing",
                    ["ConnectionStrings:Postgres"] = _connectionString
                });
        });

        return base.CreateHost(builder);
    }
}
