namespace XPertWebApp.Utility;

public class ErrorMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        await _next(context);

        // Check if the response status code is 404
        if (context.Response.StatusCode == 404)
        {
            // Redirect to the custom error page
            context.Response.Redirect("/error/notfound404");
        }

        // Check if the response status code is 404
        if (context.Response.StatusCode == 500)
        {
            // Redirect to the custom error page
            context.Response.Redirect("/error");
        }

        // Check if the response status code is 404
        if (context.Response.StatusCode == 403)
        {
            // Redirect to the custom error page
            context.Response.Redirect("/error/accessdenied");
        }
    }
}
