using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using NuGet.DependencyResolver;
using System;
using System.Text.RegularExpressions;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

[Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
public class CourseController : BaseController
{
    private readonly MySqlServerDbContext _context;
    private readonly NotificationService _notificationService;
    private readonly IStringLocalizer<Course> _localizer;

    public CourseController(MySqlServerDbContext context, NotificationService notificationService, IStringLocalizer<Course> localizer)
    {
        _context = context;
        _notificationService = notificationService;
        _localizer = localizer;
    }


    #region Crud Operaion
    //------------------------------------CRUD Operation--------------------------------
    public async Task<IActionResult> Index()
    {
        var result = await _context.Courses.Include(c => c.Department).Include(c => c.Subject).OrderByDescending(c => c.CreatedDate)
            .ToListAsync();

        if (GetLoggedInUserRole() == Enum.GetName(typeof(Constant.Role), Constant.Role.Teacher))
        {

            // Get the logged-in user's ID
            var userId = GetLoggedInUserId();

             result = result.Where(course => _context.TeacherGroups
                .Any(group => group.UserId == userId && group.DepartmentId == course.DepartmentId))
                .ToList();
        }

        return View(result);
    }

    public async Task<IActionResult> ApproveList()
    {
        return View(await _context.Courses.Where(c => c.IsApproved == false)
            .Include(c => c.Department).Include(c => c.Subject).OrderByDescending(c => c.CreatedDate)
            .ToListAsync());
    }

    // GET: Course/Create
    public async Task<IActionResult> Create()
    {
        await LoadDepartment();
        await LoadSubject();
        await LoadCourseType();
        return View();
    }

    // POST: Course/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        ValidateCourseType(course);
        CheckCourseIdUnique(course);

        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            try
            {
                // Set custom fields
                Course courseData = new Course
                {
                    DepartmentId = course.DepartmentId,
                    SubjectId = course.SubjectId,
                    CourseId = course.CourseId,
                    CourseName = course.CourseName,
                    Description = course.Description,
                    Active = course.Active,
                    Duration = course.Duration,
                    CreditPoints = course.CreditPoints,
                    CourseTypeId = course.CourseTypeId,
                    RowGuid = Guid.NewGuid(),
                    CreatedDate = DateTime.Now,
                    CreatedBy = usr,
                    IsApproved = false
                };

                SaveCourseType(course, courseData);

                _context.Add(courseData);
                await _context.SaveChangesAsync();

                //Send Notification
                await _notificationService.SendToAdminAsync("Course Created", "A new course " + courseData.CourseName + " is created.", "/course/details/" + courseData.Id);

                //Send Notification
                await _notificationService.SendToAdminAsync("Approve Course", "A new course " + courseData.CourseName + " is created & pending for approval.", "/course/approve/" + courseData.Id);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Handle exceptions, log, etc.
                throw;
            }
        }
        else
        {
            await LoadDepartment();
            await LoadSubject();
            await LoadCourseType();
        }
        return View(course);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        await LoadDepartment();
        await LoadSubject();
        await LoadCourseType();

        //LoadAudio(course); //Load on demand
        //LoadVideo(course); //Load on demand
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, Course course)
    {
        if (id != course.Id)
        {
            return NotFound();
        }

        ValidateCourseType(course);
        CheckEditCourseIdUnique(course);
        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            try
            {
                // Set custom fields
                var courseData = await _context.Courses.FindAsync(id);
                if (courseData != null)
                {
                    courseData.DepartmentId = course.DepartmentId;
                    courseData.SubjectId = course.SubjectId;
                    courseData.CourseId = course.CourseId;
                    courseData.CourseName = course.CourseName;
                    courseData.Description = course.Description;
                    courseData.Active = course.Active;
                    courseData.Duration = course.Duration;
                    courseData.CreditPoints = course.CreditPoints;
                    courseData.CourseTypeId = course.CourseTypeId;
                    courseData.RowGuid = Guid.NewGuid();
                    courseData.ModifiedDate = DateTime.Now;
                    courseData.ModifiedBy = usr;
                    courseData.IsApproved = false;
                    SaveCourseType(course, courseData);

                    _context.Update(courseData);
                    await _context.SaveChangesAsync();

                    //Send Notification
                    await _notificationService.SendToAdminAsync("Approve Course", "An edited course " + courseData.CourseName + " is pending for approval.", "/course/approve/" + courseData.Id);

                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseExists(course.Id))
                {
                    return NotFound();
                }
            }
            return RedirectToAction(nameof(Index));
        }
        else
        {
            await LoadDepartment();
            await LoadSubject();
            await LoadCourseType();
        }
        return View(course);
    }

    public async Task<IActionResult> Approve(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
                        .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        await LoadDepartment();
        await LoadSubject();
        await LoadCourseType();

        //LoadAudio(course);
        //LoadVideo(course);
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(long id, Course course)
    {
        if (id != course.Id)
        {
            return NotFound();
        }

        ValidateCourseType(course);
        CheckEditCourseIdUnique(course);
        //Get userId from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            try
            {
                // Set custom fields
                var courseData = await _context.Courses.FindAsync(id);
                if (courseData != null)
                {
                    courseData.DepartmentId = course.DepartmentId;
                    courseData.SubjectId = course.SubjectId;
                    courseData.CourseId = course.CourseId;
                    courseData.CourseName = course.CourseName;
                    courseData.Description = course.Description;
                    courseData.Active = course.Active;
                    courseData.Duration = course.Duration;
                    courseData.CreditPoints = course.CreditPoints;
                    courseData.CourseTypeId = course.CourseTypeId;
                    courseData.RowGuid = Guid.NewGuid();
                    courseData.ModifiedDate = DateTime.Now;
                    courseData.ModifiedBy = usr;
                    courseData.IsApproved = true;
                    SaveCourseType(course, courseData);

                    _context.Update(courseData);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(ApproveList));
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseExists(course.Id))
                {
                    return NotFound();
                }
            }
            return RedirectToAction("ApproveList", "Course");
        }
        else
        {
            await LoadDepartment();
            await LoadSubject();
            await LoadCourseType();
        }
        return View(course);
    }

    private void CheckCourseIdUnique(Course course)
    {

        //Check courseId already exist
        bool checkCourseId = _context.Courses.Any(e => e.CourseId == course.CourseId);
        if (checkCourseId)
        {
            string localizedString = _localizer["CourseIdExists"];
            ModelState.AddModelError(nameof(course.CourseId), localizedString);
        }
    }

    private void CheckEditCourseIdUnique(Course course)
    {
        //get existing course id

        string? extCourseId = _context.Courses
                .Where(c => c.Id == course.Id)
                .Select(c => c.CourseId)
                .FirstOrDefault();


        //Check courseId already exist
        bool checkCourseId = _context.Courses.Any(e => e.CourseId != extCourseId && e.Id != course.Id && e.CourseId == course.CourseId);
        if (checkCourseId)
        {
            string localizedString = _localizer["CourseIdExists"];
            ModelState.AddModelError(nameof(course.CourseId), localizedString);
        }
    }

    //------------------------------------End of CRUD Operation--------------------------------
    #endregion
    // GET: Course/Details/
    public async Task<IActionResult> Details(long? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
                        .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == course.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == course.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        await LoadDepartment();
        await LoadSubject();
        await LoadCourseType();

        //LoadAudio(course);
        //LoadVideo(course);
        return View(course);
    }
    // GET: Course/Delete/
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
                        .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == course.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == course.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        await LoadDepartment();
        await LoadSubject();
        await LoadCourseType();

        //LoadAudio(course);
        //LoadVideo(course);
        return View(course);
    }

    // POST: Course/Delete/
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id, string deletionReason)
    {
        try
        {
            //Get userId from session
            string? SessionuserId = HttpContext.Session.GetString("UserId");
            int? usr = int.Parse(SessionuserId);

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            // Serialize the subject object to JSON
            var dataJson = JsonConvert.SerializeObject(course);

            // Create a new DeletionLog instance
            var deletionLog = new DeleteLog
            {
                ModuleName = "Course",
                ModuleValue = dataJson, // Save the JSON data to ModuleValue
                Reason = deletionReason,
                DeletedBy = usr,
                DeletedDate = DateTime.Now
            };

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            if (course.CourseTypeId == 4)
            {
                //Delete Child records & delete parent
                await DeleteCourseAudio(course.AudioFileId);

            }
            if (course.CourseTypeId == 5)
            {
                //Delete Child records & delete parent
                await DeleteCourseVideo(course.VideoFileId);

            }

            // Save the deletion log to the database
            _context.DeleteLogs.Add(deletionLog);
            await _context.SaveChangesAsync();

            //Send Notification
            await _notificationService.SendToAdminAsync("Course Deleted", "The course " + course.CourseName + " has been deleted.", "/course");

            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (ex.Number == 547) // Constraint violation error code
        {
            // Redirect to the Subject Index page with a message
            TempData["ErrorMessage"] = "Unable to delete the course because it is associated with other records.";
            return RedirectToAction(nameof(Index));
        }
    }

    #region Other Methods
    private void ValidateCourseType(Course course)
    {
        switch (course.CourseTypeId)
        {
            case 1:
            case 6:
                if ((course.TextData?.Length < 64))
                {
                   string MinRequired = _localizer["MinRequired"];
                   ModelState.AddModelError(nameof(course.TextData), MinRequired);
                }
                break;
            case 2 when string.IsNullOrEmpty(course.BlogUrl):
                string BlogUrl = _localizer["BlogUrl"];
                ModelState.AddModelError(nameof(course.BlogUrl), BlogUrl);
                break;
            case 3 when string.IsNullOrEmpty(course.VideoUrl):
                string VideoUrl = _localizer["VideoUrl"];
                ModelState.AddModelError(nameof(course.VideoUrl), VideoUrl);
                break;
            case 4 when course.AudioFileId == null:
                // For Audio
                string Audio = _localizer["Audio"];
                ModelState.AddModelError(nameof(course.AudioFileId), Audio);
                break;
            case 5 when course.VideoFileId == null:
                // For Video
                string Video = _localizer["Video"];
                ModelState.AddModelError(nameof(course.VideoFileId), Video);
                break;
            default:
                // Handle other cases or throw exception for invalid course types
                break;
        }
    }

    private static void SaveCourseType(Course course, Course courseData)
    {
        switch (course.CourseTypeId)
        {
            case 1:
            case 6:
                if (!string.IsNullOrEmpty(course.TextData))
                {
                    courseData.TextData = course.TextData;
                    courseData.BlogUrl = null;
                    courseData.VideoUrl = null;
                    courseData.AudioFileId = null;
                    courseData.VideoFileId = null;
                }
                break;
            case 2 when !string.IsNullOrEmpty(course.BlogUrl):
                courseData.TextData = null;
                courseData.BlogUrl = course.BlogUrl;
                courseData.VideoUrl = null;
                courseData.AudioFileId = null;
                courseData.VideoFileId = null;
                break;
            case 3 when !string.IsNullOrEmpty(course.VideoUrl):
                courseData.TextData = null;
                courseData.BlogUrl = null;
                courseData.VideoUrl = course.VideoUrl;
                courseData.AudioFileId = null;
                courseData.VideoFileId = null;
                break;
            case 4:
                // For Audio
                courseData.TextData = null;
                courseData.BlogUrl = course.BlogUrl;
                courseData.VideoUrl = null;
                courseData.AudioFileId = course.AudioFileId;
                courseData.VideoFileId = null;
                break;
            case 5:
                // For Video
                courseData.TextData = null;
                courseData.BlogUrl = course.BlogUrl;
                courseData.VideoUrl = null;
                courseData.AudioFileId = null;
                courseData.VideoFileId = course.VideoFileId;
                break;
            default:
                // Handle other cases or throw exception for invalid course types
                break;
        }
    }

    [HttpGet]
    public async Task<IActionResult> LoadAudioData(int audioId, int courseTypeId)
    {
        int sendId = 0;

        if (courseTypeId == 4) //For audio
        {
            var obj = await _context.AudioFiles.Where(u => u.Id == audioId).FirstOrDefaultAsync();

            if (obj != null)
            {
                //Load audio
                // Retrieve audio byte array from the database (replace this with your actual retrieval logic)
                byte[] audioData = obj.AudioData!;

                if (audioData != null)
                {
                    // Convert byte array to base64 string
                    string base64AudioData = Convert.ToBase64String(audioData);

                    // Construct the data URL for audio
                    string audioDataURL = string.Format("data:" + obj.ContentType + ";base64,{0}", base64AudioData);
                    sendId = obj.Id;

                    // Pass the audio data URL to the view
                    return Json(new { sendId, audioDataURL, obj.ContentType, obj.FileName });
                }
            }
        }
        return Json(new { sendId });
    }


    [HttpGet]
    public async Task<IActionResult> LoadVideoData(int videoId, int courseTypeId)
    {
        int sendId = 0;

        if (courseTypeId == 5) //For audio
        {
            var obj = await _context.VideoFiles.Where(u => u.Id == videoId).FirstOrDefaultAsync();

            if (obj != null)
            {
                //Load audio
                // Retrieve audio byte array from the database (replace this with your actual retrieval logic)
                byte[] videoData = obj.VideoData!;

                if (videoData != null)
                {
                    // Convert byte array to base64 string
                    string base64AudioData = Convert.ToBase64String(videoData);

                    // Construct the data URL for audio
                    string videoDataURL = string.Format("data:" + obj.ContentType + ";base64,{0}", base64AudioData);
                    sendId = obj.Id;

                    // Pass the audio data URL to the view
                    return Json(new { sendId, videoDataURL, obj.ContentType, obj.FileName });
                }
            }
        }
        return Json(new { sendId });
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

    private async Task LoadCourseType()
    {
        List<CourseType> subjects = await _context.CourseTypes
                    .Where(d => d.Active == true)
                    .ToListAsync();

        ViewBag.CourseTypeList = new SelectList(subjects, "Id", "Name");
    }

    private bool CourseExists(long id)
    {
        return _context.Courses.Any(e => e.Id == id);
    }

    [HttpPost]
    public async Task<IActionResult> UploadAudio(IFormFile audioFile)
    {
        // Save the uploaded audio file and obtain its ID
        int audioId = await SaveAudioAsync(audioFile);

        // Return the ID of the uploaded audio file
        return Json(new { audioId });
    }

    [HttpPost]
    public async Task<IActionResult> UploadVideo(IFormFile videoFile)
    {
        // Save the uploaded audio file and obtain its ID
        int videoId = await SaveVideoAsync(videoFile);

        // Return the ID of the uploaded audio file
        return Json(new { videoId });
    }

    private async Task<int> SaveAudioAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return 0;
        }

        if (!file.ContentType.StartsWith("audio/"))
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
                    await file.CopyToAsync(memoryStream);
                    var audio = new AudioFile
                    {
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        ByteLength = file.Length,
                        AudioData = memoryStream.ToArray(),
                        Active = true,
                        RowGuid = Guid.NewGuid(),
                        CreatedDate = DateTime.Now,
                        CreatedBy = usr
                    };
                    _context.Add(audio);
                    await _context.SaveChangesAsync();
                    return audio.Id;
                }
            }
            return 0;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }
    private async Task<int> SaveVideoAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return 0;
        }

        if (!file.ContentType.StartsWith("video/"))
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
                    await file.CopyToAsync(memoryStream);
                    var video = new VideoFile
                    {
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        ByteLength = file.Length,
                        Active = true,
                        VideoData = memoryStream.ToArray(),
                        RowGuid = Guid.NewGuid(),
                        CreatedDate = DateTime.Now,
                        CreatedBy = usr
                    };
                    _context.Add(video);
                    await _context.SaveChangesAsync();
                    return video.Id;
                }
            }
            return 0;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }

    private async Task DeleteCourseAudio(int? audioId)
    {
        //Delete Existing AudioFile Group
        var courseAudioToDelete = await _context.AudioFiles
              .Where(d => d.Id == audioId)
              .ToListAsync(); // Select the entities

        if (courseAudioToDelete != null && courseAudioToDelete.Any())
        {
            _context.AudioFiles.RemoveRange(courseAudioToDelete); // Remove the selected entities
            await _context.SaveChangesAsync(); // Save changes to the database
        }
    }

    private async Task DeleteCourseVideo(int? videoId)
    {
        //Delete Existing AudioFile Group
        var courseVideoToDelete = await _context.VideoFiles
              .Where(d => d.Id == videoId)
              .ToListAsync(); // Select the entities

        if (courseVideoToDelete != null && courseVideoToDelete.Any())
        {
            _context.VideoFiles.RemoveRange(courseVideoToDelete); // Remove the selected entities
            await _context.SaveChangesAsync(); // Save changes to the database
        }
    }
    #endregion

    [HttpPost]
    public async Task<ActionResult> LoadCourseCount()
    {
        try
        {
            var count = await _context.Courses.Where(c => c.IsApproved == false).CountAsync();
            return Json(new { success = true, message = count });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }
}
