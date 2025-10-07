using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

public class ForgotController : Controller
{

    private readonly MySqlServerDbContext _context;
    private readonly MailService _mailService;

    public ForgotController(MySqlServerDbContext context, MailService mailService)
    {
        _context = context;
        _mailService = mailService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Forgot user)
    {
        if (HttpContext.Session.GetString("Email") == null)
        {

            if (ModelState.IsValid)
            {
                var uObj = await _context.Users.Where(a => a.Email.Equals(user.Email)).FirstOrDefaultAsync();  // added ! to passkey later to remove

                if (uObj != null)
                {
                    //Send mail for first time
                    await _mailService.UserRegistrationEmailAsync(uObj);

                    TempData["SuccessMsg"] = "Email sent successfully. Follow instructions.";
                    user.Email = string.Empty;
                    return View(user);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Email not found / registered.");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid email.");
            }
        }

        return View(user);
    }
}
