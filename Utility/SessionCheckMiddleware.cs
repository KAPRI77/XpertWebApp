using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace XPertWebApp.Utility;

public class SessionCheckMiddleware
{
    private readonly RequestDelegate _next;

    public SessionCheckMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        // Check if either email or role session variables are null
        if (!context.Request.Path.StartsWithSegments("/"))
        {
            if (!context.Request.Path.StartsWithSegments("/login"))
            {
                if (!context.Request.Path.StartsWithSegments("/home/login"))
                {
                    if (!context.Request.Path.StartsWithSegments("/en/forgot"))
                    {
                        // Check if either email or role session variables are null
                        if (context.Session.GetString("Email") == null || context.Session.GetString("Role") == null)
                        {
                            // Redirect to the login page
                            context.Response.Redirect("/login");
                            return;
                        }
                    }
                }
            }
        }

        await _next(context);
    }
}
