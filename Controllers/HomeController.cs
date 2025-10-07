using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Globalization;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;


public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly MySqlServerDbContext _context;
    private readonly RequestLogger _requestLogger;

    public HomeController(ILogger<HomeController> logger, MySqlServerDbContext context, RequestLogger requestLogger)
    {
        _logger = logger;
        _context = context;
        _requestLogger = requestLogger;
    }

    [Culture("home")]
    //[Authorize(Roles = nameof(Constant.Role.Admin))]
    public async Task<IActionResult> Index()
    {
        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int usr = int.Parse(SessionuserId);

        // Manually log the request
        await _requestLogger.LogRequestAsync(HttpContext, usr, "login"); //Log user activity

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Get Action
    public IActionResult Login()
    {

        if (HttpContext.Session.GetString("Email") == null)
        {
            return View();
        }
        else
        {
            return RedirectToAction("Index");
        }
    }

    public ActionResult Logout()
    {

        HttpContext.Session.Clear();
        HttpContext.Session.Remove("Email");
        HttpContext.Session.Remove("Role");
        HttpContext.Session.Remove("Culture");

        return RedirectToAction("Index", "/login");
    }

    [HttpPost]
    public IActionResult SetCulture(string culture)
    {
        // Set the culture to English or Spanish
        CultureInfo.CurrentCulture = new CultureInfo(culture);
        CultureInfo.CurrentUICulture = new CultureInfo(culture);
        HttpContext.Session.SetString("Culture", culture);

        return Ok();
    }
}
