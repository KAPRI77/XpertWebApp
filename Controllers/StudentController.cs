using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using System.Text;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

[Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
public class StudentController : BaseController
{
    private readonly MySqlServerDbContext _context;
    private readonly MailService _mailService;
    private readonly NotificationService _notificationService;
    private readonly IStringLocalizer<StudentUser> _localizer;

    public StudentController(MySqlServerDbContext context, MailService mailService, NotificationService notificationService, IStringLocalizer<StudentUser> localizer)
    {
        _context = context;
        _mailService = mailService;
        _notificationService = notificationService;
        _localizer = localizer;
    }

    #region Crud Operaion
    //------------------------------------CRUD Operation--------------------------------
    // GET: Student
    public async Task<IActionResult> Index()
    {
        var result = await _context.Users.Where(u => u.RoleId == (int)Constant.Role.Student)
            .Select(u => new StudentUserView
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Phone = u.Phone,
                Active = u.Active,
                CreatedDate = u.CreatedDate
            })
            .OrderByDescending(u => u.CreatedDate)
            .ToListAsync();

        if (GetLoggedInUserRole() == Enum.GetName(typeof(Constant.Role), Constant.Role.Teacher))
        {
            // Get the logged-in user's ID
            var userId = GetLoggedInUserId();


            // Filter the result based on the TeacherId in StudentGroups
            result = result.Where(student => _context.StudentGroups
                .Any(group => group.TeacherId == userId && group.UserId == student.Id))
                .ToList();
        }

        return View(result);
    }

    // GET: Student/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadDepartment();
        await LoadSubject();
        await LoadTeacher();

        var user = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);

        var studentgrp = await _context.StudentGroups
                    .Where(d => d.UserId == id)
                    .ToListAsync();

        if (user == null && studentgrp == null)
        {
            return NotFound();
        }
        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == user.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == user.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        var viewModel = new StudentUser
        {
            User = user,
            SelectedTeachertId = studentgrp.Select(d => d.TeacherId).FirstOrDefault(),
            SelectedDepartmentId = studentgrp.Select(d => d.DepartmentId).FirstOrDefault(),
            SelectedSubjectId = string.Join(",", studentgrp.Select(d => d.SubjectId).ToList()),
        };


        return View(viewModel);
    }

    // GET: Student/Create
    public async Task<IActionResult> Create()
    {
        await LoadDepartment();
        await LoadSubject();
        await LoadTeacher();

        User user = new User
        {
            FirstName = "",
            LastName = "",
            DisplayName = "",
            Email = ""
        };

        var viewModel = new StudentUser
        {
            User = user
        };

        return View(viewModel);
    }

    // POST: Student/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentUser Suser)
    {
        if (Suser.SelectedSubjectId == null)
        {
            string localizedString = _localizer["SelectatleastOneSubject"];
            ModelState.AddModelError(nameof(Suser.SelectedSubjectId), localizedString);
        }

        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            // Set custom fields
            User student = new User
            {
                FirstName = Suser.User!.FirstName,
                LastName = Suser.User.LastName,
                DisplayName = Suser.User.DisplayName,
                Email = Suser.User.Email,
                Phone = Suser.User.Phone,
                Active = Suser.User.Active,
                RowGuid = Guid.NewGuid(),
                CreatedDate = DateTime.Now,
                CreatedBy = usr,
                PassKey = GeneratePassword(8),
                RoleId = (int)Constant.Role.Student,
                IsApproved = true
            };

            _context.Add(student);
            await _context.SaveChangesAsync();

            int userId = student.Id; // get userId from Db

            await SaveStudentGroup(Suser, userId);

            //Send mail for first time
            await _mailService.UserRegistrationEmailAsync(student);

            //Send Notification
            await _notificationService.SendToAdminAsync("Student Created", "A new student " + student.FirstName + " is created.", "/student/details/" + student.Id);

            return RedirectToAction(nameof(Index));
        }
        else
        {
            await LoadDepartment();
            await LoadSubject();
            await LoadTeacher();
        }

        return View(Suser);
    }

    // GET: Student/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadDepartment();
        await LoadSubject();
        await LoadTeacher();

        var user = await _context.Users.FindAsync(id);
        var studentgrp = await _context.StudentGroups
                    .Where(d => d.UserId == id)
                    .ToListAsync();

        if (user == null && studentgrp == null)
        {
            return NotFound();
        }

        var viewModel = new StudentUser
        {
            User = user,
            SelectedTeachertId = studentgrp.Select(d => d.TeacherId).FirstOrDefault(),
            SelectedDepartmentId = studentgrp.Select(d => d.DepartmentId).FirstOrDefault(),
            SelectedSubjectId = string.Join(",", studentgrp.Select(d => d.SubjectId).ToList())
        };

        return View(viewModel);
    }

    // POST: Student/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentUser Suser)
    {
        if (id != Suser.User!.Id)
        {
            return NotFound();
        }

        if (Suser.SelectedSubjectId == null)
        {
            ModelState.AddModelError(nameof(Suser.SelectedSubjectId), "Please select at least one subject.");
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
                    b.SetProperty(u => u.Active, Suser.User.Active)
                   .SetProperty(x => x.FirstName, x => Suser.User.FirstName)
                   .SetProperty(x => x.LastName, x => Suser.User.LastName)
                   .SetProperty(x => x.DisplayName, x => Suser.User.DisplayName)
                   .SetProperty(x => x.Email, x => Suser.User.Email)
                   .SetProperty(x => x.Phone, x => Suser.User.Phone)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );

                await DeleteStudentGroup(id);

                //Save Student Group
                await SaveStudentGroup(Suser, id);

            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(Suser.User.Id))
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
        return View(Suser);
    }

    // GET: Student/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadDepartment();
        await LoadSubject();
        await LoadTeacher();

        var user = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);

        var studentgrp = await _context.StudentGroups
                    .Where(d => d.UserId == id)
                    .ToListAsync();

        if (user == null && studentgrp == null)
        {
            return NotFound();
        }

        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == user.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == user.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;


        var viewModel = new StudentUser
        {
            User = user,
            SelectedTeachertId = studentgrp.Select(d => d.TeacherId).FirstOrDefault(),
            SelectedDepartmentId = studentgrp.Select(d => d.DepartmentId).FirstOrDefault(),
            SelectedSubjectId = string.Join(",", studentgrp.Select(d => d.SubjectId).ToList())
        };

        return View(viewModel);
    }

    // POST: Student/Delete/5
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
                ModuleName = "Student",
                ModuleValue = dataJson, // Save the JSON data to ModuleValue
                Reason = deletionReason,
                DeletedBy = usr,
                DeletedDate = DateTime.Now
            };

            var enrollCheck = await _context.EnrollCourses.Where(e => e.StudentId == id).AnyAsync();
            if (enrollCheck)
            {
                TempData["ErrorMessage"] = "Unable to delete the student because it is associated with other records.";
                return RedirectToAction(nameof(Index));
            }

            //Delete Child records & delete parent
            await DeleteStudentGroup(id); //Child
            _context.Users.Remove(user); //Parent
            await _context.SaveChangesAsync();

            // Save the deletion log to the database
            _context.DeleteLogs.Add(deletionLog);
            await _context.SaveChangesAsync();

            //Send Notification
            await _notificationService.SendToAdminAsync("Student Deleted", "The student " + user.FirstName + " has been deleted.", "/student");

            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (ex.Number == 547)  // Constraint violation error code
        {
            // Redirect to the Subject Index page with a message
            TempData["ErrorMessage"] = "Unable to delete the student because it is associated with other records.";
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Status()
    {
        return View();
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

        if (GetLoggedInUserRole() == Enum.GetName(typeof(Constant.Role), Constant.Role.Teacher))
        {

            // Get the logged-in user's ID
            var userId = GetLoggedInUserId();

            // Filter the result based on the TeacherId in StudentGroups
            departments = departments.Where(department => _context.TeacherGroups
                .Any(group => group.UserId == userId && group.DepartmentId == department.Id))
                .ToList();
        }

        ViewBag.DepartmentList = new SelectList(departments, "Id", "Name");

    }

    private async Task LoadSubject()
    {
        List<Subject> subjects = await _context.Subjects
                    .Where(d => d.Active == true)
                    .ToListAsync();

        if (GetLoggedInUserRole() == Enum.GetName(typeof(Constant.Role), Constant.Role.Teacher))
        {

            // Get the logged-in user's ID
            var userId = GetLoggedInUserId();

            // Filter the result based on the TeacherId in StudentGroups
            subjects = subjects.Where(subject => _context.TeacherGroups
                .Any(group => group.UserId == userId && group.SubjectId == subject.Id))
                .ToList();
        }

        ViewBag.SubjectList = new SelectList(subjects, "Id", "Name");
    }

    private async Task LoadTeacher()
    {
        List<User> user = await _context.Users
                    .Where(d => d.Active == true && d.RoleId == (int)Constant.Role.Teacher)
                    .ToListAsync();

        if (GetLoggedInUserRole() == Enum.GetName(typeof(Constant.Role), Constant.Role.Teacher))
        {
            // Get the logged-in user's ID
            var userId = GetLoggedInUserId();
            user = user.Where(c => c.Id == userId).ToList();
        }

        ViewBag.TeacherList = new SelectList(user, "Id", "FirstName");
    }

    private async Task SaveStudentGroup(StudentUser Suser, int userId)
    {
        //Save Student Group
        if (!string.IsNullOrEmpty(Suser.SelectedSubjectId))
        {
            // Split the comma-separated string into individual subject IDs
            var subjectIds = Suser.SelectedSubjectId.Split(',');

            foreach (var subjectIdStr in subjectIds)
            {
                if (int.TryParse(subjectIdStr, out int subjectId))
                {
                    string? sessionId = HttpContext.Session.GetString("UserId");
                    if (!string.IsNullOrEmpty(sessionId))
                    {
                        int usr = int.Parse(sessionId);
                        StudentGroup studentgrp = new StudentGroup();
                        studentgrp.UserId = userId;
                        studentgrp.TeacherId = Suser.SelectedTeachertId;
                        studentgrp.DepartmentId = Suser.SelectedDepartmentId;
                        studentgrp.SubjectId = subjectId; // Assign each subject ID
                        studentgrp.RowGuid = Guid.NewGuid();
                        studentgrp.CreatedDate = DateTime.Now;
                        studentgrp.CreatedBy = usr;
                        studentgrp.ModifiedDate = DateTime.Now;
                        studentgrp.ModifiedBy = usr;
                        _context.Add(studentgrp);
                    }
                }
                else
                {
                    // Handle invalid subject ID
                    ModelState.AddModelError(nameof(Suser.SelectedSubjectId), "Invalid Subject.");
                }
            }
        }

        await _context.SaveChangesAsync();
    }

    private async Task DeleteStudentGroup(int id)
    {
        //Delete Existing Student Group
        var studentGrpToDelete = await _context.StudentGroups
              .Where(d => d.UserId == id)
              .ToListAsync(); // Select the entities

        if (studentGrpToDelete != null && studentGrpToDelete.Any())
        {
            _context.StudentGroups.RemoveRange(studentGrpToDelete); // Remove the selected entities
            await _context.SaveChangesAsync(); // Save changes to the database
        }
    }
    #endregion
}