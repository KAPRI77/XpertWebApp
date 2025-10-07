using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NuGet.DependencyResolver;
using System.Drawing;
using System.Text;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

[Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin))]
public class TeacherController : Controller
{
    private readonly MySqlServerDbContext _context;
    private readonly MailService _mailService;
    private readonly NotificationService _notificationService;

    public TeacherController(MySqlServerDbContext context, MailService mailService, NotificationService notificationService)
    {
        _context = context;
        _mailService = mailService;
        _notificationService = notificationService;
    }

    #region Crud Operaion
    //------------------------------------CRUD Operation--------------------------------
    // GET: Teacher
    public async Task<IActionResult> Index()
    {
        return View(await _context.Users.Where(u => u.RoleId == (int)Constant.Role.Teacher).OrderByDescending(u => u.CreatedDate)
            .ToListAsync());
    }

    // GET: Teacher/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadDepartment();
        await LoadSubject();

        var user = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);

        var teachergrp = await _context.TeacherGroups
                    .Where(d => d.UserId == id)
                    .ToListAsync();

        if (user == null && teachergrp == null)
        {
            return NotFound();
        }
        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == user.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == user.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        var viewModel = new TeacherUser
        {
            User = user,
            SelectedDepartmentId = string.Join(",", teachergrp.Select(d => d.DepartmentId).ToList()),
            SelectedSubjectId = string.Join(",", teachergrp.Select(d => d.SubjectId).ToList())
        };

        return View(viewModel);
    }

    // GET: Teacher/Create
    public async Task<IActionResult> Create()
    {
        await LoadDepartment();
        await LoadSubject();
        User user = new User
        {
            FirstName = "",
            LastName = "",
            DisplayName = "",
            Email = ""
        };

        var viewModel = new TeacherUser
        {
            User = user
        };

        return View(viewModel);
    }

    // POST: Teacher/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TeacherUser Tuser)
    {
        if (Tuser.SelectedDepartmentId == null)
        {
            ModelState.AddModelError(nameof(Tuser.SelectedDepartmentId), "Please select at least one department.");
        }
        else
        {
            await LoadDepartment();
        }
        if (Tuser.SelectedSubjectId == null)
        {
            ModelState.AddModelError(nameof(Tuser.SelectedSubjectId), "Please select at least one subject.");
        }
        else
        {
            await LoadSubject();
        }

        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            // Set custom fields
            User teacher = new User
            {
                FirstName = Tuser.User!.FirstName,
                LastName = Tuser.User.LastName,
                DisplayName = Tuser.User.DisplayName,
                Email = Tuser.User.Email,
                Phone = Tuser.User.Phone,
                Active = Tuser.User.Active,
                RowGuid = Guid.NewGuid(),
                CreatedDate = DateTime.Now,
                CreatedBy = usr,
                PassKey = GeneratePassword(8),
                RoleId = (int)Constant.Role.Teacher,
                IsApproved = true
            };

            _context.Add(teacher);
            await _context.SaveChangesAsync();

            int userId = teacher.Id; // get userId from Db

            await SaveTeacherGroup(Tuser, userId);

            //Send mail for first time
            await _mailService.UserRegistrationEmailAsync(teacher);

            //Send Notification
            await _notificationService.SendToAdminAsync("Teacher Created", "A new teacher " + teacher.FirstName + " is created.", "/teacher/details/" + teacher.Id);

            return RedirectToAction(nameof(Index));
        }
        else
        {
            await LoadDepartment();
            await LoadSubject();
        }

        return View(Tuser);
    }

    // GET: Teacher/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadDepartment();
        await LoadSubject();

        var user = await _context.Users.FindAsync(id);
        var teachergrp = await _context.TeacherGroups
                    .Where(d => d.UserId == id)
                    .ToListAsync();

        if (user == null && teachergrp == null)
        {
            return NotFound();
        }

        var viewModel = new TeacherUser
        {
            User = user,
            SelectedDepartmentId = string.Join(",", teachergrp.Select(d => d.DepartmentId).Distinct().ToList()),
            SelectedSubjectId = string.Join(",", teachergrp.Select(d => d.SubjectId).Distinct().ToList())
        };

        return View(viewModel);
    }

    // POST: Teacher/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TeacherUser Tuser)
    {
        if (id != Tuser.User!.Id)
        {
            return NotFound();
        }
        if (Tuser.SelectedDepartmentId == null)
        {
            ModelState.AddModelError(nameof(Tuser.SelectedDepartmentId), "Select at least one department.");
        }
        else
        {
            await LoadDepartment();
        }

        if (Tuser.SelectedSubjectId == null)
        {
            ModelState.AddModelError(nameof(Tuser.SelectedSubjectId), "Select at least one subject.");
        }
        else
        {
            await LoadSubject();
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
                    b.SetProperty(u => u.Active, Tuser.User.Active)
                   .SetProperty(x => x.FirstName, x => Tuser.User.FirstName)
                   .SetProperty(x => x.LastName, x => Tuser.User.LastName)
                   .SetProperty(x => x.DisplayName, x => Tuser.User.DisplayName)
                   .SetProperty(x => x.Email, x => Tuser.User.Email)
                   .SetProperty(x => x.Phone, x => Tuser.User.Phone)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );

                await DeleteTeacherGroup(id);

                //Save Teacher Group
                await SaveTeacherGroup(Tuser, id);

            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(Tuser.User.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(Tuser);
    }

    // GET: Teacher/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadDepartment();
        await LoadSubject();

        var user = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);

        var teachergrp = await _context.TeacherGroups
                    .Where(d => d.UserId == id)
                    .ToListAsync();

        if (user == null && teachergrp == null)
        {
            return NotFound();
        }
        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == user.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == user.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        var viewModel = new TeacherUser
        {
            User = user,
            SelectedDepartmentId = string.Join(",", teachergrp.Select(d => d.DepartmentId).Distinct().ToList()),
            SelectedSubjectId = string.Join(",", teachergrp.Select(d => d.SubjectId).Distinct().ToList())
        };

        return View(viewModel);
    }

    // POST: Teacher/Delete/5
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
                ModuleName = "Teacher",
                ModuleValue = dataJson, // Save the JSON data to ModuleValue
                Reason = deletionReason,
                DeletedBy = usr,
                DeletedDate = DateTime.Now
            };

            var teacherCheck = await _context.StudentGroups.Where(e => e.TeacherId == id).AnyAsync();
            if (teacherCheck)
            {
                TempData["ErrorMessage"] = "Unable to delete the teacher because it is associated with other records.";
                return RedirectToAction(nameof(Index));
            }

            //Delete Child records & delete parent
            await DeleteTeacherGroup(id); //Child
            _context.Users.Remove(user); //Parent
            await _context.SaveChangesAsync();

            // Save the deletion log to the database
            _context.DeleteLogs.Add(deletionLog);
            await _context.SaveChangesAsync();

            //Send Notification
            await _notificationService.SendToAdminAsync("Teacher Deleted", "The teacher " + user.FirstName + " has been deleted.", "/teacher");

            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (ex.Number == 547) // Constraint violation error code
        {
            // Redirect to the Subject Index page with a message
            TempData["ErrorMessage"] = "Unable to delete the teacher because it is associated with other records.";
            return RedirectToAction(nameof(Index));
        }
    }

    private bool UserExists(int id)
    {
        return _context.Users.Any(e => e.Id == id);
    }
    //------------------------------------End of CRUD Operation--------------------------------
    #endregion

    #region Other Methods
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

    private async Task LoadDepartment()
    {
        List<Department> departments = await _context.Departments
                    .Where(d => d.Active == true)
                    .ToListAsync();

        ViewBag.DepartmentList = new SelectList(departments, "Id", "Name");
    }

    private async Task LoadSubject()
    {
        List<Subject> subjects = await _context.Subjects
                    .Where(d => d.Active == true)
                    .ToListAsync();

        ViewBag.SubjectList = new SelectList(subjects, "Id", "Name");
    }

    private async Task SaveTeacherGroup(TeacherUser Tuser, int userId)
    {
        //Save Teacher Group
        if (!string.IsNullOrEmpty(Tuser.SelectedSubjectId))
        {
            // Split the comma-separated string into individual subject IDs
            var departmentIds = Tuser.SelectedDepartmentId!.Split(',');
            var subjectIds = Tuser.SelectedSubjectId.Split(',');

            foreach (var departmentIdStr in departmentIds)
            {
                foreach (var subjectIdStr in subjectIds)
                {
                    if (int.TryParse(departmentIdStr, out int departmentId))
                    {
                        if (int.TryParse(subjectIdStr, out int subjectId))
                        {
                            string? sessionId = HttpContext.Session.GetString("UserId");
                            if (!string.IsNullOrEmpty(sessionId))
                            {
                                int usr = int.Parse(sessionId);
                                TeacherGroup teachergrp = new TeacherGroup();
                                teachergrp.UserId = userId;
                                teachergrp.DepartmentId = departmentId;
                                teachergrp.SubjectId = subjectId; // Assign each subject ID
                                teachergrp.RowGuid = Guid.NewGuid();
                                teachergrp.CreatedDate = DateTime.Now;
                                teachergrp.CreatedBy = usr;
                                teachergrp.ModifiedDate = DateTime.Now;
                                teachergrp.ModifiedBy = usr;
                                _context.Add(teachergrp);
                            }
                        }
                        else
                        {
                            // Handle invalid subject ID
                            ModelState.AddModelError(nameof(Tuser.SelectedSubjectId), "Invalid Subject.");
                        }

                    }
                    else
                    {
                        // Handle invalid Department ID
                        ModelState.AddModelError(nameof(Tuser.SelectedDepartmentId), "Invalid Department.");
                    }

                }
            }
        }

        await _context.SaveChangesAsync();
    }

    private async Task DeleteTeacherGroup(int id)
    {
        //Delete Existing Teacher Group
        var teacherGrpToDelete = await _context.TeacherGroups
              .Where(d => d.UserId == id)
              .ToListAsync(); // Select the entities

        if (teacherGrpToDelete != null && teacherGrpToDelete.Any())
        {
            _context.TeacherGroups.RemoveRange(teacherGrpToDelete); // Remove the selected entities
            await _context.SaveChangesAsync(); // Save changes to the database
        }
    }
    #endregion
}