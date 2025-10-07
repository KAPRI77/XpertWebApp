using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XPertWebApp.DataAccess;

namespace XPertWebApp.Controllers;

[Authorize(Roles = nameof(Constant.Role.SuperAdmin))]
public class AuditController : Controller
{

    private readonly MySqlServerDbContext _context;

    public AuditController(MySqlServerDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Deletelog()
    {
        return View(await _context.DeleteLogs.OrderByDescending(d => d.DeletedDate)
                  .ToListAsync());
    }

    [HttpGet]
    public async Task<ActionResult> Getlog(int id)
    {
        try
        {
            var log = await _context.DeleteLogs.Where(c => c.Id == id).Select(c => c.ModuleValue).FirstOrDefaultAsync();
            return Json(new { success = true, message = log });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }
}
