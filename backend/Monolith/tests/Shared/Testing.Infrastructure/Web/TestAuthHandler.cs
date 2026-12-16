using System.Security.Claims;
using System.Text.Encodings.Web;
using Core.Application.Constants.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Testing.Infrastructure.Web;

public sealed class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";
    public const string UserIdHeader = "X-Test-UserId";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(UserIdHeader, out var userIdHeader))
            return Task.FromResult(AuthenticateResult.NoResult());

        if (!Guid.TryParse(userIdHeader.ToString(), out var userId))
            return Task.FromResult(
                AuthenticateResult.Fail("Invalid test user ID."));

        var claims = new[]
        {
            new Claim(JwtClaims.Subject, userId.ToString())
        };

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}