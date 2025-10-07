using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;

namespace XPertWebApp.Controllers;

public class NotificationController : Controller
{

    private readonly MySqlServerDbContext _context;

    public NotificationController(MySqlServerDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int usr = int.Parse(SessionuserId);

        var result = await _context.Notifications.Where(u=>u.UserId == usr)
        .ToListAsync();

        await MarkAllRead(usr);

        return View(result);
    }

    public async Task MarkAllRead(int userId)
    {
        await _context.Notifications
               .Where(u => u.UserId == userId)
        .ExecuteUpdateAsync(b =>
                   b.SetProperty(u => u.IsRead, true).SetProperty(x => x.ModifiedDate, x => DateTime.Now).SetProperty(x => x.ModifiedBy, x => userId)
                   );
    }

    public async Task MarkasRead(int id, int userId)
    {
        await _context.Notifications
               .Where(u => u.Id == id)
        .ExecuteUpdateAsync(b =>
                   b.SetProperty(u => u.IsRead, true).SetProperty(x => x.ModifiedDate, x => DateTime.Now).SetProperty(x => x.ModifiedBy, x => userId)
                   );
    }

    [HttpGet]
    public async Task<ActionResult> GetNotificationCount()
    {
        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int usr = int.Parse(SessionuserId);

        var count = await _context.Notifications
            .CountAsync(pn => pn.IsRead == false && pn.Active == true && pn.UserId == usr);

        return Json(new { success = true, message = count });
    }

    [HttpGet]
    public async Task<ActionResult> GetNotification()
    {
        try
        {
            //Get userId from session
            string? SessionuserId = HttpContext.Session.GetString("UserId");
            int usr = int.Parse(SessionuserId);


            var data = await _context.Notifications
                        .Where(c => c.UserId == usr)
                        .OrderByDescending(c => c.AssignedDate)
                        .Take(3)
                        .ToListAsync();

            return Json(new { success = true, message = data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }
}
