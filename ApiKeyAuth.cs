using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

public class ApiKeyAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    private const string ApiKeyHeaderName = "X-Api-Key";
    // Store this securely in configuration/secrets or a database in production
    private const string ValidApiKey = "my-super-secret-api-key-123";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Check if header exists
        if (!Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
        {
            return Task.FromResult(AuthenticateResult.Fail("API Key header missing."));
        }

        // Compare keys safely to prevent timing attacks
        var expectedBytes = Encoding.UTF8.GetBytes(ValidApiKey);
        var actualBytes = Encoding.UTF8.GetBytes(extractedApiKey.ToString());

        if (!CryptographicOperations.FixedTimeEquals(expectedBytes, actualBytes))
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid API Key."));
        }

        // Create identity claims for the authenticated client
        var claims = new[] { new Claim(ClaimTypes.Name, "ServiceClientA") };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}