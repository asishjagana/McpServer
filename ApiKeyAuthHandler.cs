using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

public class ApiKeyAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IConfiguration _configuration;

    public ApiKeyAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IConfiguration configuration
    )
        : base(options, logger, encoder, clock)
    {
        _configuration = configuration;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var headerValue))
            return Task.FromResult(AuthenticateResult.Fail("Missing Authorization Header"));

        var token = headerValue.ToString().Replace("Bearer ", "").Trim();

        var validKeys = _configuration.GetSection("ApiKeys").Get<Dictionary<string, string[]>>();

        if (validKeys == null || !validKeys.ContainsKey(token))
            return Task.FromResult(AuthenticateResult.Fail("Invalid API Key"));

        var claims = new List<Claim> { new Claim(ClaimTypes.Name, token) };

        foreach (var tool in validKeys[token])
        {
            claims.Add(new Claim("ToolAccess", tool));
        }

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
