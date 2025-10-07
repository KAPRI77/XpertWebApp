using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace XPertWebApp.Controllers;

public class BaseController : Controller
{
    protected string GetCulture()
    {
        string culture = HttpContext.Session.GetString("Culture");
        //bool isSpanish = !string.IsNullOrEmpty(culture) && culture.ToLower() == "es";
        if(!string.IsNullOrEmpty(culture))
        {
            return culture.ToLower();
        }
        else
        {
            return "en";
        }
    }

    protected int GetLoggedInUserId()
    {
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int usr = int.Parse(SessionuserId);
        return usr;
    }

    protected string GetLoggedInUserRole()
    {
        // Get the logged-in user's role
        string? userRole = HttpContext.Session.GetString("Role");
        return userRole;
    }
}
