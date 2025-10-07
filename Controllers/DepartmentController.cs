using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

[Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin))]
public class DepartmentController : BaseController
{
    private readonly MySqlServerDbContext _context;
    private readonly NotificationService _notificationService;

    public DepartmentController(MySqlServerDbContext context, NotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    //------------------------------------CRUD Operation--------------------------------
    // GET: Departments
    public async Task<IActionResult> Index()
    {
        return View(await _context.Departments.OrderByDescending(s => s.CreatedDate).Where(s => s.Culture == GetCulture())
            .ToListAsync());
    }

    // GET: Departments/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var department = await _context.Departments
            .FirstOrDefaultAsync(m => m.Id == id);
        if (department == null)
        {
            return NotFound();
        }
         // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == department.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == department.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        return View(department);
    }

    // GET: Departments/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Departments/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Active")] Department department)
    {
        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            try
            {
                // Set custom fields
                department.RowGuid = Guid.NewGuid();
                department.CreatedDate = DateTime.Now;
                department.CreatedBy = usr;
				department.Culture = GetCulture();

                _context.Add(department);
                await _context.SaveChangesAsync();

                //Send Notification
                await _notificationService.SendToAdminAsync("Department Created", "A new department " + department.Name + " is created.", "/department/details/" + department.Id);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Handle exceptions, log, etc.
                throw;
            }
        }
        return View(department);
    }

    // GET: Departments/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound();
        }

        return View(department);
    }

    // POST: Departments/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Active")] Department department)
    {
        if (id != department.Id)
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
                await _context.Departments
               .Where(u => u.Id == id)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(u => u.Name, department.Name)
                    .SetProperty(u => u.Active, department.Active)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   .SetProperty(x => x.Culture, x => GetCulture())
                   );
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DepartmentExists(department.Id))
                {
                    return NotFound();
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(department);
    }

    // GET: Departments/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var department = await _context.Departments
            .FirstOrDefaultAsync(m => m.Id == id);
        if (department == null)
        {
            return NotFound();
        }
        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == department.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == department.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        return View(department);
    }

    // POST: Departments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, string deletionReason)
    {
        try
        {
            //Get userId from session
            string? SessionuserId = HttpContext.Session.GetString("UserId");
            int? usr = int.Parse(SessionuserId);

            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            // Serialize the subject object to JSON
            var dataJson = JsonConvert.SerializeObject(department);

            // Create a new DeletionLog instance
            var deletionLog = new DeleteLog
            {
                ModuleName = "Department",
                ModuleValue = dataJson, // Save the JSON data to ModuleValue
                Reason = deletionReason,
                DeletedBy = usr,
                DeletedDate = DateTime.Now
            };

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            // Save the deletion log to the database
            _context.DeleteLogs.Add(deletionLog);
            await _context.SaveChangesAsync();

            //Send Notification
            await _notificationService.SendToAdminAsync("Department Deleted", "The department " + department.Name + " has been deleted.", "/department");

            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (ex.Number == 547) // Constraint violation error code
        {
            // Redirect to the Subject Index page with a message
            TempData["ErrorMessage"] = "Unable to delete the department because it is associated with other records.";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool DepartmentExists(int id)
    {
        return _context.Departments.Any(e => e.Id == id);
    }

    //------------------------------------End of CRUD Operation--------------------------------
}
