namespace XPertWebApp.Utility;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

public class CustomAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    [Obsolete]
    public CustomAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IHttpContextAccessor httpContextAccessor)
        : base(options, logger, encoder, clock)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Get the HttpContext
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            // HttpContext is null, return failure
            return AuthenticateResult.Fail("HttpContext is null.");
        }

        // Get user email and role from session
        string? userEmail = httpContext.Session.GetString("Email");
        string? userRole = httpContext.Session.GetString("Role");

        // Check if either email or role is missing
        if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(userRole))
        {
            // User email or role is missing, return failure
            return AuthenticateResult.Fail("User email or role is missing.");
        }

        // Create claims and authentication ticket
        var claims = new[] {
        new Claim(ClaimTypes.Name, userEmail),
        new Claim(ClaimTypes.Role, userRole)
    };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return await Task.FromResult(AuthenticateResult.Success(ticket));
    }

}
