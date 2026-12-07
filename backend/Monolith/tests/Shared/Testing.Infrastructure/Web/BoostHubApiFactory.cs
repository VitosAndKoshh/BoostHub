using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Testing.Infrastructure.Web;

public sealed class BoostHubApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public BoostHubApiFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Postgres", _connectionString);

        builder.UseSetting("Admin:Email", "integration-admin@boosthub.test");
        builder.UseSetting("Admin:Password", "Integration_Test_Admin_123!");

        builder.UseSetting("AccessToken:Lifetime", "15");
        builder.UseSetting(
            "AccessToken:SecretKey",
            "integration-test-secret-key-at-least-32-bytes-long");

        builder.ConfigureTestServices(services =>
        {
            services
                .AddAuthentication(options =>
                {
                    options.DefaultScheme = TestAuthHandler.SchemeName;
                    options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.SchemeName,
                    _ => { });
        });
    }
}