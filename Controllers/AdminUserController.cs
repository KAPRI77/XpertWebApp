using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Text;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

[Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin))]
public class AdminUserController : Controller
{
    private readonly MySqlServerDbContext _context;
    private readonly MailService _mailService;
    private readonly NotificationService _notificationService;

    public AdminUserController(MySqlServerDbContext context, MailService mailService, NotificationService notificationService)
    {
        _context = context;
        _mailService = mailService;
        _notificationService = notificationService;
    }

    //------------------------------------CRUD Operation--------------------------------
    // GET: AdminUser
    public async Task<IActionResult> Index()
    {
        return View(await _context.Users.Where(u => u.RoleId == (int)Constant.Role.Admin).OrderByDescending(u => u.CreatedDate)
            .ToListAsync());
    }

    [Authorize(Roles = nameof(Constant.Role.SuperAdmin))]
    public async Task<IActionResult> ApproveList()
    {
        return View(await _context.Users.Where(u => u.RoleId == (int)Constant.Role.Admin && u.IsApproved == false).OrderByDescending(u => u.CreatedDate)
          .ToListAsync());
    }

    // GET: AdminUser/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == user.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == user.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        return View(user);
    }

    // GET: AdminUser/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: AdminUser/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,DisplayName,Email,Phone,Active")] User user)
    {
        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            // Set custom fields
            user.RowGuid = Guid.NewGuid();
            user.CreatedDate = DateTime.Now;
            user.CreatedBy = usr;
            user.PassKey = GeneratePassword(8);
            user.RoleId = (int)Constant.Role.Admin;
            user.IsApproved = false;

            _context.Add(user);
            await _context.SaveChangesAsync();

            //Send Notification
            await _notificationService.SendToSuperAdminAsync("Admin Created", "A new admin user " + user.FirstName + " is created & waiting for your approval.", "/adminuser/details/" + user.Id);

            return RedirectToAction(nameof(Index));
        }
        return View(user);
    }

    // GET: AdminUser/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }

    // POST: AdminUser/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,DisplayName,Email,Phone,Active")] User user)
    {
        if (id != user.Id)
        {
            return NotFound();
        }

        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            try
            {
                // Set custom fields
                await _context.Users
               .Where(u => u.Id == id)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(u => u.Active, user.Active)
                   .SetProperty(x => x.FirstName, x => user.FirstName)
                   .SetProperty(x => x.LastName, x => user.LastName)
                   .SetProperty(x => x.DisplayName, x => user.DisplayName)
                   .SetProperty(x => x.Email, x => user.Email)
                   .SetProperty(x => x.Phone, x => user.Phone)
                   .SetProperty(x => x.IsApproved, false)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(user.Id))
                {
                    return NotFound();
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(user);
    }

    // GET: AdminUser/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == user.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == user.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        return View(user);
    }

    // POST: AdminUser/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, string deletionReason)
    {
        try
        {
            //Get userId from session
            string? SessionuserId = HttpContext.Session.GetString("UserId");
            int? usr = int.Parse(SessionuserId);

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Serialize the subject object to JSON
            var dataJson = JsonConvert.SerializeObject(user);

            // Create a new DeletionLog instance
            var deletionLog = new DeleteLog
            {
                ModuleName = "Admin",
                ModuleValue = dataJson, // Save the JSON data to ModuleValue
                Reason = deletionReason,
                DeletedBy = usr,
                DeletedDate = DateTime.Now
            };

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            // Save the deletion log to the database
            _context.DeleteLogs.Add(deletionLog);
            await _context.SaveChangesAsync();

            //Send Notification
            await _notificationService.SendToSuperAdminAsync("Admin Deleted", "An admin user " + user.FirstName + " has been deleted.", "/adminuser");

            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (ex.Number == 547) // Constraint violation error code
        {
            // Redirect to the Subject Index page with a message
            TempData["ErrorMessage"] = "Unable to delete the admin because it is associated with other records.";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool UserExists(int id)
    {
        return _context.Users.Any(e => e.Id == id);
    }

    [Authorize(Roles = nameof(Constant.Role.SuperAdmin))]
    public async Task<IActionResult> Approve(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users.FirstOrDefaultAsync(c => c.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    [Authorize(Roles = nameof(Constant.Role.SuperAdmin))]
    [HttpPost, ActionName("Approve")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, User user)
    {
        if (id != user.Id)
        {
            return NotFound();
        }

        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            try
            {
                // Set custom fields
                await _context.Users
               .Where(u => u.Id == id)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(u => u.Active, user.Active)
                   .SetProperty(x => x.IsApproved, true)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );

                //Send mail for first time
                var userObj = await _context.Users.FindAsync(id);
                if (userObj != null)
                {
                    await _mailService.UserRegistrationEmailAsync(userObj);
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(user.Id))
                {
                    return NotFound();
                }
            }
            return RedirectToAction("ApproveList", "AdminUser");
        }
        return View(user);
    }

    //------------------------------------End of CRUD Operation--------------------------------
    private string GeneratePassword(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        StringBuilder password = new StringBuilder();

        Random random = new Random();
        for (int i = 0; i < length; i++)
        {
            int index = random.Next(chars.Length);
            password.Append(chars[index]);
        }

        return password.ToString();
    }

    [HttpPost]
    public async Task<ActionResult> LoadAdminCount()
    {
        try
        {
            var count = await _context.Users.Where(c => c.IsApproved == false && c.RoleId == (int)Constant.Role.Admin).CountAsync();
            return Json(new { success = true, message = count });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }
}
