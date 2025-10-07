using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;

namespace XPertWebApp.Controllers;

public class ProfileController : Controller
{
    private readonly MySqlServerDbContext _context;

    public ProfileController(MySqlServerDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        //Get userId session
        string? userId = HttpContext.Session.GetString("UserId");

        if (!string.IsNullOrEmpty(userId))
        {
            int uid = int.Parse(userId);

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == uid);

            if (User.IsInRole(nameof(Constant.Role.Admin)))
            {
                if (user == null)
                {
                    return NotFound();
                }
                var AdminviewModel = new Profile
                {
                    Email = user!.Email,
                    DisplayName = user.DisplayName,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Phone = user.Phone,
                    SubscribeEmail = user.SubscribeEmail ?? false,
                    SubscribeWeb = user.SubscribeWeb ?? false,
                    Role = Constant.Role.Admin.ToString(),
                    StoreData = user.StoreData,
                };
                return View(AdminviewModel);
            }
            else if (User.IsInRole(nameof(Constant.Role.Student)))
            {
                var studentgroup = await _context.StudentGroups
                         .Where(d => d.UserId == uid)
                         .Include(c => c.Department)
                         .Include(c => c.User)
                         .ToListAsync();

                if (user == null && studentgroup == null)
                {
                    return NotFound();
                }

                await LoadSubject();

                var viewModel = new Profile
                {

                    Email = user!.Email,
                    DisplayName = user.DisplayName,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Phone = user.Phone,
                    DepartmentName = studentgroup.Select(d => d.Department!.Name).FirstOrDefault(),
                    TeacherName = studentgroup.Select(d => d.User!.FirstName).FirstOrDefault(),
                    SelectedSubjectId = string.Join(",", studentgroup.Select(d => d.SubjectId).ToList()),
                    Role = Constant.Role.Student.ToString(),
                    SubscribeEmail = user.SubscribeEmail ?? false,
                    SubscribeWeb = user.SubscribeWeb ?? false,
                    StoreData = user.StoreData,
                };

                return View(viewModel);
            }
            else if (User.IsInRole(nameof(Constant.Role.Teacher)))
            {
                var teachergroup = await _context.TeacherGroups
                         .Where(d => d.UserId == uid)
                         .Include(c => c.Department)
                         .Include(c => c.User)
                         .ToListAsync();

                if (user == null && teachergroup == null)
                {
                    return NotFound();
                }

                await LoadSubject();
                await LoadDepartment();

                var viewModel = new Profile
                {

                    Email = user!.Email,
                    DisplayName = user.DisplayName,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Phone = user.Phone,
                    SelectedSubjectId = string.Join(",", teachergroup.Select(d => d.SubjectId).ToList()),
                    SelectedDepartmentId = string.Join(",", teachergroup.Select(d => d.DepartmentId).ToList()),
                    Role = Constant.Role.Teacher.ToString(),
                    SubscribeEmail = user.SubscribeEmail ?? false,
                    SubscribeWeb = user.SubscribeWeb ?? false,
                    StoreData = user.StoreData,
                };
                return View(viewModel);
            }
        }
        return RedirectToAction("Index", "Login");
    }
    [HttpPost]
    public async Task<ActionResult> SaveAboutYou(string displayName)
    {
        try
        {
            //Get userId session
            string? userId = HttpContext.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(userId))
            {
                int usr = int.Parse(userId);

                // Set custom fields
                await _context.Users
               .Where(u => u.Id == usr)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(x => x.DisplayName, x => displayName)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );

                HttpContext.Session.SetString("DisplayName", displayName); //set the new value in session
            }
            return Json(new { success = true, message = "Profile details saved successfully." });
        }

        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }

    // Save GeneralInfo
    [HttpPost]
    public async Task<ActionResult> SaveGeneralInfo(string firstName, string lastName, long phone)
    {
        try
        {
            //Get userId session
            string? userId = HttpContext.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(userId))
            {
                int usr = int.Parse(userId);

                // Set custom fields
                await _context.Users
               .Where(u => u.Id == usr)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(x => x.FirstName, x => firstName)
                    .SetProperty(x => x.LastName, x => lastName)
                    .SetProperty(x => x.Phone, x => phone)
                    .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                    .SetProperty(x => x.ModifiedBy, x => usr)
                   );
            }
            return Json(new { success = true, message = "General info saved successfully." });
        }

        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }

    // Save New Password
    [HttpPost]
    public async Task<ActionResult> SaveNewPassword(string currentPassword, string newPassword)
    {
        try
        {
            //Get userId session
            string? userId = HttpContext.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(userId))
            {
                int usr = int.Parse(userId);

                // check for old pwd
                var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == usr);

                if (user!.PassKey != currentPassword)
                {
                    return Json(new { success = false, message = "Old password does not match." });
                }

                // Set custom fields
                await _context.Users
               .Where(u => u.Id == usr)
               .ExecuteUpdateAsync(b =>
                     b.SetProperty(x => x.PassKey, x => newPassword)
                      .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                      .SetProperty(x => x.ModifiedBy, x => usr)
                   );
            }
            return Json(new { success = true, message = "Password changed successfully." });
        }

        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }
    // Save Email Notification
    [HttpPost]
    public async Task<ActionResult> SaveEmailNotification(bool EmailCheckBox)
    {
        try
        {
            //Get userId session
            string? userId = HttpContext.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(userId))
            {
                int usr = int.Parse(userId);

                // Set custom fields
                await _context.Users
               .Where(u => u.Id == usr)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(x => x.SubscribeEmail, x => EmailCheckBox)
                    .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                    .SetProperty(x => x.ModifiedBy, x => 1)
                   );
            }
            return Json(new { success = true, message = "Email notification successfully." });
        }

        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }

    // Save Web Notification
    [HttpPost]
    public async Task<ActionResult> SaveWebNotification(bool WebCheckBox)
    {
        try
        {
            //Get userId session
            string? userId = HttpContext.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(userId))
            {
                int usr = int.Parse(userId);

                // Set custom fields
                await _context.Users
               .Where(u => u.Id == usr)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(x => x.SubscribeWeb, x => WebCheckBox)
                    .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                    .SetProperty(x => x.ModifiedBy, x => usr)
                   );
            }
            return Json(new { success = true, message = "Web notification saved successfully." });
        }

        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }

    // Save Store Data field
    [HttpPost]
    public async Task<ActionResult> SaveStoreData(string storeData)
    {
        try
        {
            //Get userId session
            string? userId = HttpContext.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(userId))
            {
                int usr = int.Parse(userId);

                // Set custom fields
                await _context.Users
               .Where(u => u.Id == usr)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(x => x.StoreData, x => storeData)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );
            }
            return Json(new { success = true, message = "Data / links saved successfully." });
        }

        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }


    //LoaderTeacherName();
    //Load DepartmentName();
    private async Task LoadSubject()
    {
        List<Subject> subjects = await _context.Subjects
                    .Where(d => d.Active == true)
                    .OrderBy(s=>s.Name)
                    .ToListAsync();

        List<SelectListItem> selectListItems = subjects.Select(s => new SelectListItem
        {
            Value = s.Id.ToString(),
            Text = $"{s.Name}|{s.Description}" // Encode Name and Description together
        }).ToList();

        ViewBag.SubjectList = new SelectList(selectListItems, "Value", "Text");
    }

    private async Task LoadDepartment()
    {
        List<Department> departments = await _context.Departments
                    .Where(d => d.Active == true)
                    .OrderBy(s => s.Name)
                    .ToListAsync();

        ViewBag.DepartmentList = new SelectList(departments, "Id", "Name");
    }

    [HttpPost]
    public async Task<IActionResult> UploadImage(IFormFile imgFile)
    {
        // Save the uploaded audio file and obtain its ID
        int imageId = await SaveImageAsync(imgFile);

        // Return the ID of the uploaded audio file
        return Json(new { imageId });
    }

    private async Task<int> SaveImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return 0;
        }

        if (!file.ContentType.StartsWith("image/"))
        {
            return 0;
        }

        try
        {
            using (var memoryStream = new MemoryStream())
            {
                string? userId = HttpContext.Session.GetString("UserId");

                if (!string.IsNullOrEmpty(userId))
                {
                    int usr = int.Parse(userId);

                    var oldimg = await (from i in _context.ImageFiles
                                join us in _context.Users on i.Id equals us.ImageFileId
                                where us.Id == usr
                                select i).FirstOrDefaultAsync();

                    await file.CopyToAsync(memoryStream);
                    var image = new ImageFile
                    {
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        ByteLength = file.Length,
                        Active = true,
                        ImageData = memoryStream.ToArray(),
                        RowGuid = Guid.NewGuid(),
                        CreatedDate = DateTime.Now,
                        CreatedBy = usr
                    };
                    _context.Add(image);
                    await _context.SaveChangesAsync();

                    // Set custom fields
                    await _context.Users
                   .Where(u => u.Id == usr)
                   .ExecuteUpdateAsync(b =>
                        b.SetProperty(x => x.ImageFileId, x => image.Id)
                       .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                       .SetProperty(x => x.ModifiedBy, x => usr)
                       );


                    if (oldimg != null)
                    {
                        //Delete existing Image from DB
                        _context.ImageFiles.Remove(oldimg);
                        await _context.SaveChangesAsync();
                    }

                    return image.Id;
                }
            }
            return 0;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }

    [HttpGet]
    public async Task<IActionResult> LoadProfilePic()
    {
        string? userId = HttpContext.Session.GetString("UserId");
        int imageId = 0;

        if (!string.IsNullOrEmpty(userId))
        {
            int usr = int.Parse(userId);

            var userObj = await _context.Users.Where(u => u.Id == usr).FirstOrDefaultAsync();

            if (userObj != null)
            {
                if (userObj.ImageFileId != 0 || userObj.ImageFileId != null)
                {
                    var imgObj = await _context.ImageFiles.Where(u => u.Id == userObj.ImageFileId!).FirstOrDefaultAsync();
                    if (imgObj != null)
                    {
                        byte[] imageData = imgObj.ImageData;
                        string imageUrl = "data:" + imgObj.ContentType + ";base64," + Convert.ToBase64String(imageData);
                        imageId = imgObj.Id;
                        return Json(new { imageId, imageUrl });
                    }
                }
            }
        }
        return Json(new { imageId });
    }
}
