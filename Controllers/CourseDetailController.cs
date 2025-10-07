using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

[Authorize(Roles = nameof(Constant.Role.Student))]
public class CourseDetailController : Controller
{
    private readonly MySqlServerDbContext _context;
    private readonly NotificationService _notificationService;

    public CourseDetailController(MySqlServerDbContext context, NotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<IActionResult> View(long? Id)
    {
        // change progress & status 

        if (Id == 0)
        {
            return NotFound();
        }

        //get userid from session
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        var result = await (from st in _context.StudentCourses
                            join e in _context.EnrollCourses on st.EnrollCourseId equals e.Id
                            join c in _context.Courses on e.CourseId equals c.Id
                            join d in _context.Departments on c.DepartmentId equals d.Id
                            join s in _context.Subjects on c.SubjectId equals s.Id
                            where st.Id == Id
                            select new CourseDetail
                            {
                                DepartmentName = d.Name,
                                SubjectName = s.Name,
                                AssignedDate = e.AssignedDate,
                                StudentCourse = new StudentCourse
                                {
                                    Remarks = st.Remarks,
                                    CourseStatusId = st.CourseStatusId,
                                    Percentage = st.Percentage,
                                    Id = st.Id,
                                    CompletionDate = st.CompletionDate,
                                    EnrollCourseId = st.EnrollCourseId,
                                },
                                Course = new Course
                                {
                                    Id = c.Id,
                                    DepartmentId = c.DepartmentId,
                                    SubjectId = c.SubjectId,
                                    CourseId = c.CourseId,
                                    CourseTypeId = c.CourseTypeId,
                                    CourseName = c.CourseName,
                                    Description = c.Description,
                                    Duration = c.Duration,
                                    CreditPoints = c.CreditPoints,
                                    BlogUrl = c.BlogUrl,
                                    TextData = c.TextData,
                                    VideoUrl = c.VideoUrl,
                                    AudioFileId = c.AudioFileId,
                                    VideoFileId = c.VideoFileId,
                                }
                            }).FirstOrDefaultAsync();



        if (result != null)
        {
            if (result.StudentCourse.CourseStatusId == (int)Constant.CourseStatus.Pending)
            {
                // Set custom fields
                await _context.StudentCourses
               .Where(u => u.Id == result.StudentCourse.Id)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(u => u.CourseStatusId, (int)Constant.CourseStatus.InProgress)
                   .SetProperty(x => x.Percentage, x => (int)Constant.CoursePercentage.Twenty)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );
            }

            if (result.StudentCourse.CourseStatusId == (int)Constant.CourseStatus.InProgress && result.StudentCourse.Percentage == (int)Constant.CoursePercentage.Twenty)
            {
                // Set custom fields
                await _context.StudentCourses
               .Where(u => u.Id == result.StudentCourse.Id)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(u => u.CourseStatusId, (int)Constant.CourseStatus.InProgress)
                   .SetProperty(x => x.Percentage, x => (int)Constant.CoursePercentage.Forty)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );
            }

            if (result.StudentCourse.CourseStatusId == (int)Constant.CourseStatus.InProgress && result.StudentCourse.Percentage == (int)Constant.CoursePercentage.Forty)
            {
                // Set custom fields
                await _context.StudentCourses
               .Where(u => u.Id == result.StudentCourse.Id)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(u => u.CourseStatusId, (int)Constant.CourseStatus.InProgress)
                   .SetProperty(x => x.Percentage, x => (int)Constant.CoursePercentage.Sixty)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );
            }
            if (result.StudentCourse.CourseStatusId == (int)Constant.CourseStatus.InProgress && result.StudentCourse.Percentage == (int)Constant.CoursePercentage.Sixty)
            {
                // Set custom fields
                await _context.StudentCourses
               .Where(u => u.Id == result.StudentCourse.Id)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(u => u.CourseStatusId, (int)Constant.CourseStatus.InProgress)
                   .SetProperty(x => x.Percentage, x => (int)Constant.CoursePercentage.Eighty)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );
            }

            LoadAudio(result.Course!);
            LoadVideo(result.Course!);
        }
        else
        {
            return NotFound();
        }

        return View(result);
    }

    // Save Remark field
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CourseDetail courseDetail)
    {
        //if (id != courseDetail.Id)
        //{
        //    return NotFound();
        //}

        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int? usr = int.Parse(SessionuserId);

        if (ModelState.IsValid)
        {
            try
            {
                // Set custom fields
                await _context.StudentCourses
               .Where(u => u.Id == courseDetail.StudentCourse.Id)
               .ExecuteUpdateAsync(b =>
                    b.SetProperty(u => u.Remarks, courseDetail.StudentCourse.Remarks)
                    .SetProperty(x => x.CourseStatusId, x => (int)Constant.CourseStatus.Complete)
                    .SetProperty(x => x.Percentage, x => (int)Constant.CoursePercentage.Hundred)
                   .SetProperty(x => x.ModifiedDate, x => DateTime.Now)
                   .SetProperty(x => x.CompletionDate, x => DateTime.Now)
                   .SetProperty(x => x.ModifiedBy, x => usr)
                   );

                //Send Notification
                var userName = await _context.Users.Where(u => u.Id == usr).Select(u => u.FirstName).FirstOrDefaultAsync();
                var teacherId = await _context.StudentGroups.Where(u => u.UserId == usr).Select(u => u.TeacherId).FirstOrDefaultAsync();
                await _notificationService.SendToAdminAsync("Course Completed", userName + " completed a course that was assigned.", "/enrollcourse/assign/" + usr);
                await _notificationService.SendToTeacherAsync(teacherId, "Course Completed", userName + " completed a course that was assigned.", "/enrollcourse/assign/" + usr);
            }
            catch (DbUpdateConcurrencyException)
            {
                //if (!SubjectExists(subject.Id))
                //{
                //    return NotFound();
                //}
            }
        }
        return RedirectToAction("Index", "StudentCourse");
    }
    private void LoadAudio(Course course)
    {

        if (course.CourseTypeId == 4) //For audio
        {
            var audioFile = _context.AudioFiles.Where(a => a.Id == course.AudioFileId).FirstOrDefault();

            if (audioFile != null)
            {
                //Load audio
                // Retrieve audio byte array from the database (replace this with your actual retrieval logic)
                byte[] audioData = audioFile!.AudioData!;

                if (audioData != null)
                {
                    // Convert byte array to base64 string
                    string base64AudioData = Convert.ToBase64String(audioData);

                    // Construct the data URL for audio
                    string audioDataURL = string.Format("data:" + audioFile.ContentType + ";base64,{0}", base64AudioData);

                    // Pass the audio data URL to the view
                    ViewBag.AudioDataURL = audioDataURL;
                    ViewBag.AudioType = audioFile.ContentType;
                    ViewBag.AudioFileName = audioFile.FileName;
                }
            }
        }
    }

    private void LoadVideo(Course course)
    {
        if (course.CourseTypeId == 5) //For video
        {
            var videoFile = _context.VideoFiles.Where(a => a.Id == course.VideoFileId).FirstOrDefault();

            if (videoFile != null)
            {
                //Load audio
                // Retrieve audio byte array from the database (replace this with your actual retrieval logic)
                byte[] videoData = videoFile!.VideoData!;

                if (videoData != null)
                {
                    // Convert byte array to base64 string
                    string base64AudioData = Convert.ToBase64String(videoData);

                    // Construct the data URL for audio
                    string audioDataURL = string.Format("data:" + videoFile.ContentType + ";base64,{0}", base64AudioData);

                    // Pass the audio data URL to the view
                    ViewBag.VideoDataURL = audioDataURL;
                    ViewBag.VideoType = videoFile.ContentType;
                    ViewBag.VideoFileName = videoFile.FileName;
                }
            }
        }
    }
}
