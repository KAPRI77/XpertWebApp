using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Drawing;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

[Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin))]
public class SubjectController : BaseController
{
    private readonly MySqlServerDbContext _context;
    private readonly NotificationService _notificationService;

    public SubjectController(MySqlServerDbContext context, NotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    //------------------------------------CRUD Operation--------------------------------
    // GET: Subject
    public async Task<IActionResult> Index()
    {
        return View(await _context.Subjects.OrderByDescending(s => s.CreatedDate).Where(s => s.Culture == GetCulture())
            .ToListAsync());
    }

    // GET: Subject/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var subject = await _context.Subjects
            .FirstOrDefaultAsync(m => m.Id == id);
        if (subject == null)
        {
            return NotFound();
        }

        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == subject.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == subject.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        return View(subject);
    }

    // GET: Subject/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Subject/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Active")] Subject subject)
    {
        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            try
            {
                // Set custom fields
                subject.RowGuid = Guid.NewGuid();
                subject.CreatedDate = DateTime.Now;
                subject.CreatedBy = usr;
                subject.Culture = GetCulture();

                _context.Add(subject);
                await _context.SaveChangesAsync();

                //Send Notification
                await _notificationService.SendToAdminAsync("Subject Created", "A new subject " + subject.Name + " is created.", "/subject/details/" + subject.Id);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Handle exceptions, log, etc.
                throw;
            }
        }
        return View(subject);
    }

    // GET: Subject/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null)
        {
            return NotFound();
        }

        return View(subject);
    }

    // POST: Subject/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Active")] Subject subject)
    {
        if (id != subject.Id)
        {
            return NotFound();
        }

        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            try
            {
                // Set custom fields
                await _context.Subjects
               .Where(u => u.Id == id)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(u => u.Name, subject.Name)
                    .SetProperty(u => u.Description, subject.Description)
                    .SetProperty(u => u.Active, subject.Active)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   .SetProperty(x => x.Culture, x => GetCulture())
                   );
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SubjectExists(subject.Id))
                {
                    return NotFound();
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(subject);
    }

    // GET: Subject/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var subject = await _context.Subjects
            .FirstOrDefaultAsync(m => m.Id == id);
        if (subject == null)
        {
            return NotFound();
        }

        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == subject.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == subject.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        return View(subject);
    }

    private bool SubjectExists(int id)
    {
        return _context.Subjects.Any(e => e.Id == id);
    }

    // POST: Subject/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, string deletionReason)
    {
        try
        {
            //Get userId from session
            string? SessionuserId = HttpContext.Session.GetString("UserId");
            int? usr = int.Parse(SessionuserId);

            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }

            // Serialize the subject object to JSON
            var dataJson = JsonConvert.SerializeObject(subject);

            // Create a new DeletionLog instance
            var deletionLog = new DeleteLog
            {
                ModuleName = "Subject",
                ModuleValue = dataJson, // Save the JSON data to ModuleValue
                Reason = deletionReason,
                DeletedBy = usr,
                DeletedDate = DateTime.Now
            };

            // Remove the subject from the Subjects DbSet
            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();

            // Save the deletion log to the database
            _context.DeleteLogs.Add(deletionLog);
            await _context.SaveChangesAsync();

            //Send Notification
            await _notificationService.SendToAdminAsync("Subject Deleted", "The subject " + subject.Name + " has been deleted.", "/subject");

            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (ex.Number == 547) // Constraint violation error code
        {
            // Redirect to the Subject Index page with a message
            TempData["ErrorMessage"] = "Unable to delete the subject because it is associated with other records.";
            return RedirectToAction(nameof(Index));
        }
    }
    //------------------------------------End of CRUD Operation--------------------------------
}
