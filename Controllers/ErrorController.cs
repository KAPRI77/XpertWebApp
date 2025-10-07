using Microsoft.AspNetCore.Mvc;

namespace XPertWebApp.Controllers;

public class ErrorController : Controller
{
	public IActionResult Index()
	{
		return View();
	}

	public IActionResult NotFound404()
	{
		return View();
	}

    public IActionResult AccessDenied()
    {
        return View();
    }
}
