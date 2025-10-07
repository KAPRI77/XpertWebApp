using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.RegularExpressions;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;

namespace XPertWebApp.Controllers;

public class LoginController : Controller
{

    private readonly MySqlServerDbContext _context;

    public LoginController(MySqlServerDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(UserLogin u)
    {
        if (HttpContext.Session.GetString("Email") == null)
        {
            if (ModelState.IsValid)
            {
                var uObj = await _context.Users.Where(a => a.Email.Equals(u.Email) && a.PassKey!.Equals(u.Password)).FirstOrDefaultAsync();  // added ! to passkey later to remove

                if (uObj != null)
                {
                    if (uObj.Active == true && uObj.IsApproved == true)
                    {
                        HttpContext.Session.SetString("Email", uObj.Email.ToString());
                        HttpContext.Session.SetString("DisplayName", uObj.DisplayName.ToString());
                        HttpContext.Session.SetString("UserId", uObj.Id.ToString());

                        // Get user role
                        int? userRole = uObj.RoleId; // Assuming Role is a property in your User model
                        if (userRole != null)
                        {
                            HttpContext.Session.SetString("Role", Enum.GetName(typeof(Constant.Role), userRole)!);
                        }
                        else
                        {
                            HttpContext.Session.Remove("Role"); // Remove the session variable if role is null
                        }

                        // Set the culture to English or Spanish
                        CultureInfo.CurrentCulture = new CultureInfo("en");
                        CultureInfo.CurrentUICulture = new CultureInfo("en");
                        HttpContext.Session.SetString("Culture", "en");

                        // Redirect based on user role
                        if (userRole == (int)Constant.Role.SuperAdmin || userRole == (int)Constant.Role.Admin)
                        {
                            return RedirectToAction("Index", "Home", new { culture = "en" });
                        }
                        else if (userRole == (int)Constant.Role.Teacher)
                        {
                            //return RedirectToAction("UserDashboard", "User");
                            return RedirectToAction("Index", "Home", new { culture = "en" });
                        }
                        else if (userRole == (int)Constant.Role.Student)
                        {
                            //return RedirectToAction("UserDashboard", "User");
                            return RedirectToAction("Index", "Home", new { culture = "en" });
                        }
                        else
                        {
                            return RedirectToAction("Index");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "User is not Active, contact administrator.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid Email or Password");
                }

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid Email or Password");
            }
        }
        else
        {
            return RedirectToAction("Index");
        }

        return View(u);
    }
}

