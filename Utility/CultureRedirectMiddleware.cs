using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Globalization;
using System.Linq;

namespace XPertWebApp.Utility;

public class CultureRedirectMiddleware
{
    private readonly RequestDelegate _next;

    public CultureRedirectMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        // Get the path of the request
        var path = context.Request.Path;

        // Supported culture prefixes
        var supportedCultures = new[] { "/en", "/es", "/zh-CN" }; // Add more cultures as needed

        // URLs that should be excluded from redirection
        var excludedUrls = new[] { "/login", "/logout", "/forgot" }; // Add more excluded URLs as needed

        // Get the current culture name
        var currentCultureName = context.Session.GetString("Culture");

        // Check if the path starts with any supported culture prefix
        bool isSupportedCulture = supportedCultures.Any(culture => path.StartsWithSegments(new PathString(culture)));

        // Check if the path is one of the excluded URLs
        bool isExcludedUrl = excludedUrls.Any(url => url.Equals(path, StringComparison.OrdinalIgnoreCase));

        // If the path does not start with any supported culture prefix and is not an excluded URL, redirect to a URL with the user-defined culture or default to English
        if (!isSupportedCulture && !isExcludedUrl)
        {
            // Determine the target culture
            var targetCulture = string.IsNullOrWhiteSpace(currentCultureName) ? "en" : currentCultureName;

            // Construct the redirect URL with the target culture
            var redirectUrl = $"/{targetCulture}{path}";

            // Redirect to the new URL
            context.Response.Redirect(redirectUrl);
            return;
        }

        // Continue processing the request pipeline
        await _next(context);
    }


    //public async Task Invoke(HttpContext context)
    //{
    //    // Get the path of the request
    //    var path = context.Request.Path;

    //    // Define URLs that should be excluded from redirection
    //    var excludedUrls = new List<string> { "/login", "/logout" }; // Add additional URLs as needed

    //    // Check if the path starts with any excluded URL
    //    bool isExcludedUrl = excludedUrls.Any(url => path.StartsWithSegments(new PathString(url)));

    //    // If the path does not start with a culture segment and is not an excluded URL, redirect to a URL with the default culture
    //    if (!path.StartsWithSegments(new PathString("/en")) && !path.StartsWithSegments(new PathString("/es")) && !isExcludedUrl)
    //    {
    //        // Get the default culture (e.g., "en" for English)
    //        var defaultCulture = "en"; // Change this to your default culture

    //        // Construct the redirect URL with the default culture
    //        var redirectUrl = $"/{defaultCulture}{path}";

    //        // Redirect to the new URL
    //        context.Response.Redirect(redirectUrl);
    //        return;
    //    }

    //    // Continue processing the request pipeline
    //    await _next(context);
    //}
}
