using Microsoft.AspNetCore.Mvc;

namespace XPertWebApp.Utility;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public class CultureAttribute : RouteAttribute
{
    public CultureAttribute(string template) : base("{culture}/" + template)
    {
        // Set the culture placeholder in the route template
    }
}

