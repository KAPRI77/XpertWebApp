using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Threading.Tasks;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

public class EnrollCourseController : Controller
{
    private readonly MySqlServerDbContext _context;
    private readonly MailService _mailService;

    public EnrollCourseController(MySqlServerDbContext context, MailService mailService)
    {
        _context = context;
        _mailService = mailService;
    }

    public IActionResult Index()
    {
        var enrollCourses = (from u in _context.Users
                             join g in _context.StudentGroups on u.Id equals g.UserId
                             join d in _context.Departments on g.DepartmentId equals d.Id
                             join s in _context.Subjects on g.SubjectId equals s.Id
                             where u.RoleId == (int)Constant.Role.Student && u.Active == true
                             select new { u.Id, u.FirstName, u.LastName, DepartmentName = d.Name, SubjectName = s.Name })
                    .AsEnumerable()
                    .GroupBy(x => new { x.Id, x.FirstName, x.LastName })
                    .Select(grouped => new StudentEnrollCourse
                    {
                        Id = grouped.Key.Id,
                        FirstName = grouped.Key.FirstName,
                        LastName = grouped.Key.LastName,
                        Department = string.Join(", ", grouped.Select(x => x.DepartmentName).Distinct().OrderBy(x => x)),
                        Subjects = string.Join(", ", grouped.Select(x => x.SubjectName).Distinct().OrderBy(x => x))
                    })
                    .ToList();

        return View(enrollCourses);
    }

    public async Task<IActionResult> Assign(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }


        await LoadSubject(id);


        var assignCourse = await (from u in _context.Users
                                  join g in _context.StudentGroups on u.Id equals g.UserId
                                  join d in _context.Departments on g.DepartmentId equals d.Id
                                  join t in _context.Users on g.TeacherId equals t.Id
                                  where u.Id == id && u.Active == true
                                  select new AssignCourse
                                  {
                                      FirstName = u.FirstName,
                                      LastName = u.LastName,
                                      DepartmentName = d.Name,
                                      TeacherName = t.FirstName,
                                      DepartmentId = d.Id

                                  }).FirstOrDefaultAsync();

        return View(assignCourse);
    }

    [HttpPost]
    public async Task<ActionResult> SaveEnrollCourse(int studentId, string selectedCourseIds)
    {
        try
        {
            //Get userId session
            string? userId = HttpContext.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(userId))
            {
                int usr = int.Parse(userId);

                // Split the comma-separated course IDs
                var courseIds = selectedCourseIds.Split(',', StringSplitOptions.RemoveEmptyEntries);

                foreach (var courseIdString in courseIds)
                {
                    if (int.TryParse(courseIdString, out int courseId))
                    {
                        // Set custom fields
                        EnrollCourse enrollCourse = new EnrollCourse
                        {
                            StudentId = studentId,
                            CourseId = courseId,
                            AssignedDate = DateTime.Now,
                            Active = true,
                            RowGuid = Guid.NewGuid(),
                            CreatedDate = DateTime.Now,
                            CreatedBy = usr
                        };

                        _context.Add(enrollCourse);
                        await _context.SaveChangesAsync();

                        long id = enrollCourse.Id; // get userId from Db

                        //StudentCourse 
                        // Set custom fields
                        StudentCourse studentCourse = new StudentCourse
                        {
                            EnrollCourseId = id,
                            CourseStatusId = (int)Constant.CourseStatus.Pending,
                            Percentage = 0, // initially 0% 
                            Active = true,
                            RowGuid = Guid.NewGuid(),
                            CreatedDate = DateTime.Now,
                            CreatedBy = usr
                        };

                        _context.Add(studentCourse);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            return Json(new { success = true, message = "Course(s) assigned to student successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }

    [HttpPost]
    public async Task<ActionResult> DeleteEnrollCourse(long id)
    {
        try
        {
            var studentCourse = await _context.StudentCourses.FindAsync(id);

            if (studentCourse != null)
            {
                long enrollCourseId = studentCourse.EnrollCourseId;

                _context.StudentCourses.Remove(studentCourse);
                await _context.SaveChangesAsync();

                var enrollCourse = await _context.EnrollCourses.FindAsync(enrollCourseId);

                if (enrollCourse != null)
                {
                    _context.EnrollCourses.Remove(enrollCourse);
                    await _context.SaveChangesAsync();
                }
            }

            return Json(new { success = true, message = "Course deleted successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }


    private async Task LoadSubject(int? id)
    {
        var subjects = await (from s in _context.Subjects
                              join g in _context.StudentGroups on s.Id equals g.SubjectId
                              where s.Active == true && g.UserId == id
                              select new Subject
                              {
                                  Name = s.Name,
                                  Id = s.Id,
                                  Description = s.Description,
                              }).ToListAsync();

        ViewBag.SubjectList = new SelectList(subjects, "Id", "Name");
    }

    private async Task<List<Course>> LoadCourse(int studentId, int deptId, int subjectId)
    {
        var coursesNotEnrolled = await (from c in _context.Courses
                                        where c.Active == true
                                         && c.IsApproved == true
                                        && c.SubjectId == subjectId
                                        && c.DepartmentId == deptId
                                    && !_context.EnrollCourses.Any(e => e.CourseId == c.Id && e.StudentId == studentId)
                                        orderby c.CreatedDate descending
                                        select new Course
                                        {
                                            Id = c.Id,
                                            CourseId = c.CourseId,
                                            CourseName = c.CourseName,
                                            Description = c.Description,
                                            Duration = c.Duration,
                                            CreditPoints = c.CreditPoints,
                                            SubjectId = subjectId,
                                            DepartmentId = deptId,
                                            CourseTypeId = c.CourseTypeId,
                                        }).ToListAsync();


        return coursesNotEnrolled;
    }

    public async Task<IActionResult> RenderCourseList(int studentId, int deptId, int subjectId)
    {
        var courses = await LoadCourse(studentId, deptId, subjectId);

        // Create an instance of AssignCourse model
        var model = new AssignCourse
        {
            SelectedSubjectId = subjectId,
            DepartmentId = deptId,
            CourseList = courses
        };

        return PartialView("_CourseList", model);
    }

    private async Task<List<StudentAssignedCourse>> LoadStudentCourse(int studentId)
    {
        var coursesEnrolled = await (from c in _context.Courses
                                     join e in _context.EnrollCourses on c.Id equals e.CourseId
                                     join s in _context.StudentCourses on e.Id equals s.EnrollCourseId
                                     where c.Active == true && c.IsApproved == true && e.StudentId == studentId
                                     orderby e.AssignedDate descending
                                     select new StudentAssignedCourse
                                     {
                                         CId = c.Id,
                                         StudentCourseId = s.Id,
                                         CourseId = c.CourseId,
                                         CourseName = c.CourseName,
                                         AssignedOn = e.AssignedDate,
                                         CompletedDate = s.CompletionDate,
                                         CourseStatusId = s.CourseStatusId,
                                         ActiveDays = EF.Functions.DateDiffDay(e.AssignedDate, DateTime.Now)
                                     }).ToListAsync();

        return coursesEnrolled;
    }

    public async Task<IActionResult> RenderStudentCourseList(int studentId)
    {
        var courses = await LoadStudentCourse(studentId);

        // Create an instance of AssignCourse model
        var model = new AssignCourse
        {
            StudentAssignedCourseList = courses
        };

        return PartialView("_StudentCourseList", model);
    }

    private bool UserExists(int id)
    {
        return _context.Users.Any(e => e.Id == id);
    }

    [HttpPost]
    public async Task<ActionResult> SendReminderMail(long id)
    {
        try
        {
            var coursesEnrolled = await (from c in _context.Courses
                                         join e in _context.EnrollCourses on c.Id equals e.CourseId
                                         join s in _context.StudentCourses on e.Id equals s.EnrollCourseId
                                         join u in _context.Users on e.StudentId equals u.Id
                                         join d in _context.Departments on c.DepartmentId equals d.Id
                                         join su in _context.Subjects on c.SubjectId equals su.Id
                                         where c.Active == true && c.IsApproved == true && s.Id == id
                                         orderby e.AssignedDate descending
                                         select new AssignedCourseList
                                         {
                                             CId = c.Id,
                                             Id = s.Id,
                                             CourseCode = c.CourseId,
                                             CourseName = c.CourseName,
                                             AssignedOn = e.AssignedDate,
                                             CompletedDate = s.CompletionDate,
                                             CourseStatusId = s.CourseStatusId,
                                             ActiveDays = EF.Functions.DateDiffDay(DateTime.Now, e.AssignedDate),
                                             UserEmail = u.Email,
                                             FirstName = u.FirstName,
                                             DepartmentName = d.Name,
                                             SubjectName = su.Name
                                         }).FirstOrDefaultAsync();

            if (coursesEnrolled != null)
            {
                await _mailService.SendReminderEmailAsync(coursesEnrolled);
                return Json(new { success = true, message = "Email sent to student successfully." });
            }
            else
            {
                return Json(new { success = false, message = "Course not found." });
            }


        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }

    public async Task<IActionResult> RenderStudentExamList(int studentId)
    {
        var exams = await LoadStudentExam(studentId);

        // Create an instance of AssignCourse model
        var model = new AssignCourse
        {
            StudentAssignedExamList = exams
        };

        return PartialView("_StudentExamStatus", model);
    }

    private async Task<List<StudentAssignedExam>> LoadStudentExam(int studentId)
    {

        var examsEnrolled = await (from ec in _context.EnrollCourses
                                   join sc in _context.StudentCourses on ec.Id equals sc.EnrollCourseId
                                   join s in _context.SetExams on ec.CourseId equals s.CourseId
                                   join es in _context.ExamStatusus on new { SetExamId = s.Id, UserId = studentId } equals new { es.SetExamId, es.UserId } into esGroup
                                   from es in esGroup.DefaultIfEmpty()
                                   where ec.StudentId == studentId && sc.CourseStatusId == 3
                                   orderby (es.AttemptDate) descending
                                   select new StudentAssignedExam
                                   {
                                       SetExamId = s.Id,
                                       ExamName = s.ExamName,
                                       AccessLevel = s.AccessLevel,
                                       AttemptDate = (DateTime?)es.AttemptDate,
                                       PassPercentage = s.PassPercentage,
                                       QuestionCount = s.QuestionCount,
                                       NoOfCorrectAnswer = (int?)es.NoOfCorrectAnswer,
                                       PercentageScore = (int?)es.PercentageScore,
                                       CompletedDate = (DateTime?)es.CompletedDate,
                                       PassStatus = (bool?)es.PassStatus
                                   }).ToListAsync();



        //var examsEnrolled = await (from s in _context.SetExams
        //                             join e in _context.ExamStatusus on s.Id equals e.SetExamId
        //                             where e.UserId == studentId
        //                             orderby e.AttemptDate descending
        //                             select new StudentAssignedExam
        //                             {
        //                                 SetExamId = s.Id,
        //                                 ExamName = s.ExamName,
        //                                 AccessLevel = s.AccessLevel,
        //                                 AttemptDate = e.AttemptDate,
        //                                 PassPercentage = s.PassPercentage,
        //                                 QuestionCount = s.QuestionCount,
        //                                 NoOfCorrectAnswer = e.NoOfCorrectAnswer,
        //                                 PercentageScore = e.PercentageScore,
        //                                 CompletedDate = e.CompletedDate,
        //                                 PassStatus = e.PassStatus
        //                             }).ToListAsync();

        return examsEnrolled;
    }

    [HttpPost]
    public async Task<ActionResult> SendExamReminderMail(long id, int studentId)
    {
        try
        {
            var examEnrolled = await (from s in _context.SetExams
                                         where s.Id == id
                                         select new SetExam
                                         {
                                             Id = s.Id,
                                             ExamName = s.ExamName,
                                             AccessLevel = s.AccessLevel,
                                         }).FirstOrDefaultAsync();

            if (examEnrolled != null)
            {
                var user  = _context.Users.Where(c=>c.Id == studentId).FirstOrDefault();   
                if(user!= null)
                {
                    await _mailService.SendExamReminderEmailAsync(examEnrolled, user);
                    return Json(new { success = true, message = "Email sent to student successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Student not found." });
                }
            }
            else
            {
                return Json(new { success = false, message = "Exam not found." });
            }


        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }
}
