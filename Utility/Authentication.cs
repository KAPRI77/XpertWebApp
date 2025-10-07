using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace XPertWebApp.Utility;

public class Authentication : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        if (filterContext.HttpContext.Session.GetString("Email") == null)
        {
            filterContext.Result = new RedirectToRouteResult(
            new RouteValueDictionary {
                                { "Controller", "Home" },
                                { "Action", "Login" }
                        });
        }
    }
}
