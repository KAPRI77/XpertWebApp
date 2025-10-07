using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using XPertWebApp.Utility;

namespace XPertWebApp.Controllers;

public class ExamController : BaseController
{
    private readonly MySqlServerDbContext _context;
    private readonly NotificationService _notificationService;

    public ExamController(MySqlServerDbContext context, NotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
    public async Task<IActionResult> Index()
    {
        var result = await _context.SetExams.Include(c => c.Course).OrderByDescending(c => c.CreatedDate).ToListAsync();

        if (GetLoggedInUserRole() == Enum.GetName(typeof(Constant.Role), Constant.Role.Teacher))
        {

            // Get the logged-in user's ID
            var userId = GetLoggedInUserId();

            result = result.Where(se =>
            _context.TeacherGroups.Any(tg => tg.UserId == userId && tg.DepartmentId == se.Course.DepartmentId))
            .ToList();
        }

        return View(result);
    }

    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin))]
    public async Task<IActionResult> ApproveList()
    {
        return View(await _context.SetExams.Include(c => c.Course).Where(c => c.IsApproved == false).OrderByDescending(c => c.CreatedDate)
           .ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadCourse();
        return View();
    }

    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadCourse();

        var exam = await (from e in _context.SetExams
                          join q in _context.ExamQuestions on e.Id equals q.SetExamId into questions
                          where e.Id == id
                          select new SetExam
                          {
                              Id = e.Id,
                              ExamName = e.ExamName,
                              AccessLevel = e.AccessLevel,
                              PassPercentage = e.PassPercentage,
                              QuestionCount = e.QuestionCount,
                              CourseId = e.CourseId,
                              Duration = e.Duration,
                              Active = e.Active,
                              Questions = questions.Select(q => new QuestionModel
                              {
                                  Question = q.QText,
                                  Options = new List<string> { q.OptionA, q.OptionB, q.OptionC, q.OptionD },
                                  CorrectOption = q.CorrectOption
                              }).ToList()
                          }).FirstOrDefaultAsync();

        if (exam == null)
        {
            return NotFound();
        }

        return View(exam);
    }
    //To view the exam list
    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
    public async Task<IActionResult> View(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadCourse();

        var exam = await (from e in _context.SetExams
                          join q in _context.ExamQuestions on e.Id equals q.SetExamId into questions
                          where e.Id == id
                          select new SetExam
                          {
                              Id = e.Id,
                              ExamName = e.ExamName,
                              AccessLevel = e.AccessLevel,
                              PassPercentage = e.PassPercentage,
                              QuestionCount = e.QuestionCount,
                              CourseId = e.CourseId,
                              Duration = e.Duration,
                              Active = e.Active,
                              CreatedDate = e.CreatedDate,
                              ModifiedDate = e.ModifiedDate,
                              CreatedBy = e.CreatedBy,
                              ModifiedBy = e.ModifiedBy,
                              Questions = questions.Select(q => new QuestionModel
                              {
                                  Question = q.QText,
                                  Options = new List<string> { q.OptionA, q.OptionB, q.OptionC, q.OptionD },
                                  CorrectOption = q.CorrectOption
                              }).ToList()
                          }).FirstOrDefaultAsync();

        if (exam == null)
        {
            return NotFound();
        }
        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == exam.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == exam.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        return View(exam);
    }

    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
    // GET: GetExam/Delete/
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadCourse();

        var exam = await (from e in _context.SetExams
                          join q in _context.ExamQuestions on e.Id equals q.SetExamId into questions
                          where e.Id == id
                          select new SetExam
                          {
                              Id = e.Id,
                              ExamName = e.ExamName,
                              AccessLevel = e.AccessLevel,
                              PassPercentage = e.PassPercentage,
                              QuestionCount = e.QuestionCount,
                              CourseId = e.CourseId,
                              Duration = e.Duration,
                              Active = e.Active,
                              CreatedDate = e.CreatedDate,
                              ModifiedDate = e.ModifiedDate,
                              CreatedBy = e.CreatedBy,
                              ModifiedBy = e.ModifiedBy,
                              Questions = questions.Select(q => new QuestionModel
                              {
                                  Question = q.QText,
                                  Options = new List<string> { q.OptionA, q.OptionB, q.OptionC, q.OptionD },
                                  CorrectOption = q.CorrectOption
                              }).ToList()
                          }).FirstOrDefaultAsync();

        if (exam == null)
        {
            return NotFound();
        }

        // get firstname to display created and modified name
        ViewBag.CreatedByName = (await _context.Users.Where(d => d.Id == exam.CreatedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;
        ViewBag.ModifiedByName = (await _context.Users.Where(d => d.Id == exam.ModifiedBy).Select(d => d.FirstName).FirstOrDefaultAsync()) ?? string.Empty;

        return View(exam);
    }

    // POST: SetExam/Delete/
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
    public async Task<IActionResult> DeleteConfirmed(long id, string deletionReason)
    {
        try
        {
            //Get userId from session
            string? SessionuserId = HttpContext.Session.GetString("UserId");
            int? usr = int.Parse(SessionuserId);

            var setExams = await _context.SetExams.FindAsync(id);
            if (setExams == null)
            {
                return NotFound();
            }

            // Serialize the subject object to JSON
            var dataJson = JsonConvert.SerializeObject(setExams);

            // Create a new DeletionLog instance
            var deletionLog = new DeleteLog
            {
                ModuleName = "SetExam",
                ModuleValue = dataJson, // Save the JSON data to ModuleValue
                Reason = deletionReason,
                DeletedBy = usr,
                DeletedDate = DateTime.Now
            };

            var studentExam = await _context.ExamStatusus.Where(e => e.SetExamId == id).AnyAsync();
            if (studentExam)
            {
                TempData["ErrorMessage"] = "Unable to delete the exam because it is associated with other records.";
                return RedirectToAction(nameof(Index));
            }

            //Delete Child records & delete parent
            await ExamQuestionsChild(id); //Child
            _context.SetExams.Remove(setExams); //Parent         

            // Save the deletion log to the database
            _context.DeleteLogs.Add(deletionLog);
            await _context.SaveChangesAsync();

            //Send Notification
            await _notificationService.SendToAdminAsync("Exam Deleted", "The Exam " + setExams.ExamName + " has been deleted.", "/exam");

            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (ex.Number == 547) // Constraint violation error code
        {
            // Redirect to the Subject Index page with a message
            TempData["ErrorMessage"] = "Unable to delete the exam because it is associated with other records.";
            return RedirectToAction(nameof(Index));
        }
    }

    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin))]
    public async Task<IActionResult> Approve(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await LoadCourse();

        var exam = await (from e in _context.SetExams
                          join q in _context.ExamQuestions on e.Id equals q.SetExamId into questions
                          where e.Id == id
                          select new SetExam
                          {
                              Id = e.Id,
                              ExamName = e.ExamName,
                              AccessLevel = e.AccessLevel,
                              PassPercentage = e.PassPercentage,
                              QuestionCount = e.QuestionCount,
                              CourseId = e.CourseId,
                              Duration = e.Duration,
                              Active = e.Active,
                              Questions = questions.Select(q => new QuestionModel
                              {
                                  Question = q.QText,
                                  Options = new List<string> { q.OptionA, q.OptionB, q.OptionC, q.OptionD },
                                  CorrectOption = q.CorrectOption
                              }).ToList()
                          }).FirstOrDefaultAsync();

        if (exam == null)
        {
            return NotFound();
        }

        return View(exam);
    }

    [HttpPost]
    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
    public async Task<IActionResult> SaveExam([FromBody] SetExam examData)
    {
        // Process the received questions and save them to the database
        // Set custom fields

        try
        {
            string? SessionuserId = HttpContext.Session.GetString("UserId");
            int? usr = int.Parse(SessionuserId);

            SetExam exam = new SetExam
            {
                ExamName = examData.ExamName,
                PassPercentage = examData.PassPercentage,
                AccessLevel = examData.AccessLevel,
                Duration = examData.Duration,
                CourseId = examData.CourseId,
                QuestionCount = examData.QuestionCount,
                Active = true,
                RowGuid = Guid.NewGuid(),
                CreatedDate = DateTime.Now,
                CreatedBy = usr,
                IsApproved = false
            };

            _context.Add(exam);
            await _context.SaveChangesAsync();

            long dbExamId = exam.Id; // getExamId from Db

            if (examData.Questions != null)
            {
                //Save Question & answers
                foreach (var data in examData.Questions)
                {
                    // Save each question to the database
                    ExamQuestion question = new ExamQuestion
                    {
                        SetExamId = dbExamId,
                        QText = data.Question,
                        OptionA = data.Options[0],
                        OptionB = data.Options[1],
                        OptionC = data.Options[2],
                        OptionD = data.Options[3],
                        CorrectOption = data.CorrectOption,
                        Active = true,
                        RowGuid = Guid.NewGuid(),
                        CreatedDate = DateTime.Now,
                        CreatedBy = usr,
                    };
                    _context.Add(question);
                }
                await _context.SaveChangesAsync();

                //Send Notification
                await _notificationService.SendToAdminAsync("Exam Created", "A new exam " + exam.ExamName + " is created.", "/exam/details/" + exam.Id);

                //Send Notification
                await _notificationService.SendToAdminAsync("Approve Exam", "A new exam " + exam.ExamName + " is created & pending for approval.", "/exam/approve/" + exam.Id);
            }
        }
        catch (Exception ex)
        {

        }

        // Return a success response if needed
        return Ok();
    }

    [HttpPost]
    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
    public async Task<IActionResult> EditExam([FromBody] SetExam examData)
    {
        // Process the received questions and save them to the database
        // Set custom fields

        try
        {
            string? SessionuserId = HttpContext.Session.GetString("UserId");
            int? usr = int.Parse(SessionuserId);

            var examDbData = await _context.SetExams.FindAsync(examData.Id);
            if (examDbData != null)
            {
                examDbData.ExamName = examData.ExamName;
                examDbData.PassPercentage = examData.PassPercentage;
                examDbData.AccessLevel = examData.AccessLevel;
                examDbData.Duration = examData.Duration;
                examDbData.CourseId = examData.CourseId;
                examDbData.QuestionCount = examData.QuestionCount;
                examDbData.Active = examData.Active;
                examDbData.ModifiedDate = DateTime.Now;
                examDbData.ModifiedBy = usr;
                examDbData.IsApproved = false;

                _context.Update(examDbData);
                await _context.SaveChangesAsync();


                if (examData.Questions != null)
                {
                    //Delete existing 
                    var questionDbData = await _context.ExamQuestions.Where(c => c.SetExamId == examData.Id).ToListAsync();

                    if (questionDbData != null)
                    {
                        _context.ExamQuestions.RemoveRange(questionDbData);
                        await _context.SaveChangesAsync();

                        //Save Question & answers
                        foreach (var data in examData.Questions)
                        {
                            // Save each question to the database
                            ExamQuestion question = new ExamQuestion
                            {
                                SetExamId = examData.Id,
                                QText = data.Question,
                                OptionA = data.Options[0],
                                OptionB = data.Options[1],
                                OptionC = data.Options[2],
                                OptionD = data.Options[3],
                                CorrectOption = data.CorrectOption,
                                Active = true,
                                RowGuid = Guid.NewGuid(),
                                CreatedDate = DateTime.Now,
                                CreatedBy = usr
                            };
                            _context.Add(question);
                        }
                        await _context.SaveChangesAsync();
                    }
                }

                //Send Notification
                await _notificationService.SendToAdminAsync("Approve Exam", "An edited exam " + examData.ExamName + " is pending for approval.", "/exam/approve/" + examData.Id);
            }
        }
        catch (Exception ex)
        {

        }

        // Return a success response if needed
        return Ok();
    }

    [HttpPost]
    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
    public async Task<IActionResult> ApproveExam([FromBody] SetExam examData)
    {
        // Process the received questions and save them to the database
        // Set custom fields

        try
        {
            string? SessionuserId = HttpContext.Session.GetString("UserId");
            int? usr = int.Parse(SessionuserId);

            var examDbData = await _context.SetExams.FindAsync(examData.Id);
            if (examDbData != null)
            {
                examDbData.ExamName = examData.ExamName;
                examDbData.PassPercentage = examData.PassPercentage;
                examDbData.AccessLevel = examData.AccessLevel;
                examDbData.Duration = examData.Duration;
                examDbData.CourseId = examData.CourseId;
                examDbData.QuestionCount = examData.QuestionCount;
                examDbData.Active = examData.Active;
                examDbData.ModifiedDate = DateTime.Now;
                examDbData.ModifiedBy = usr;
                examDbData.IsApproved = true;

                _context.Update(examDbData);
                await _context.SaveChangesAsync();


                if (examData.Questions != null)
                {
                    //Delete existing 
                    var questionDbData = await _context.ExamQuestions.Where(c => c.SetExamId == examData.Id).ToListAsync();

                    if (questionDbData != null)
                    {
                        _context.ExamQuestions.RemoveRange(questionDbData);
                        await _context.SaveChangesAsync();

                        //Save Question & answers
                        foreach (var data in examData.Questions)
                        {
                            // Save each question to the database
                            ExamQuestion question = new ExamQuestion
                            {
                                SetExamId = examData.Id,
                                QText = data.Question,
                                OptionA = data.Options[0],
                                OptionB = data.Options[1],
                                OptionC = data.Options[2],
                                OptionD = data.Options[3],
                                CorrectOption = data.CorrectOption,
                                Active = true,
                                RowGuid = Guid.NewGuid(),
                                CreatedDate = DateTime.Now,
                                CreatedBy = usr
                            };
                            _context.Add(question);
                        }
                        await _context.SaveChangesAsync();
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }

        // Return a success response if needed
        return Ok();
    }

    private async Task LoadCourse()
    {
        var courses = await (from s in _context.Courses
                             where s.Active == true && s.IsApproved == true
                             select new Course
                             {
                                 CourseName = s.CourseName,
                                 Id = s.Id,
                                 SubjectId = s.SubjectId,
                                 Duration = s.Duration,
                                 Description = s.Description,
                                 DepartmentId = s.DepartmentId,
                                 CreditPoints = s.CreditPoints,
                                 CourseId = s.CourseId,
                                 CourseTypeId = s.CourseTypeId,
                             }).OrderBy(s => s.CourseName)
                              .ToListAsync();


        if (GetLoggedInUserRole() == Enum.GetName(typeof(Constant.Role), Constant.Role.Teacher))
        {

            // Get the logged-in user's ID
            var userId = GetLoggedInUserId();

            courses = courses.Where(course => _context.TeacherGroups
               .Any(group => group.UserId == userId && group.DepartmentId == course.DepartmentId))
               .ToList();
        }

        ViewBag.CourseList = new SelectList(courses, "Id", "CourseName");
    }

    [HttpPost]
    [Authorize(Roles = nameof(Constant.Role.SuperAdmin) + "," + nameof(Constant.Role.Admin) + "," + nameof(Constant.Role.Teacher))]
    public async Task<ActionResult> LoadExamCount()
    {
        try
        {
            var count = await _context.SetExams.Where(c => c.IsApproved == false).CountAsync();
            return Json(new { success = true, message = count });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }

    [Authorize(Roles = nameof(Constant.Role.Student))]
    public async Task<ActionResult> Start(long id)
    {
        if (id != 0)
        {
            var questions = await GetQuestionsFromDatabase(id); // Replace this with your method to get questions
            return View(questions);
        }
        return NotFound();
    }


    private async Task<ExamQuiz> GetQuestionsFromDatabase(long id)
    {
        string? SessionuserId = HttpContext.Session.GetString("UserId");
        int usr = int.Parse(SessionuserId);

        var username = await _context.Users.Where(u => u.Id == usr).Select(u => u.FirstName).FirstOrDefaultAsync();

        var questions = await (from e in _context.SetExams
                               join q in _context.ExamQuestions on e.Id equals q.SetExamId
                               where e.Id == id && e.IsApproved == true && e.Active == true
                               select new
                               {
                                   Exam = new SetExam
                                   {
                                       Id = e.Id,
                                       ExamName = e.ExamName,
                                       PassPercentage = e.PassPercentage,
                                       AccessLevel = e.AccessLevel,
                                       Duration = e.Duration,
                                       QuestionCount = e.QuestionCount,
                                       CourseId = e.CourseId
                                   },
                                   ExamQuestion = new ExamQuestion
                                   {
                                       Id = q.Id,
                                       QText = q.QText,
                                       OptionA = q.OptionA,
                                       OptionB = q.OptionB,
                                       OptionC = q.OptionC,
                                       OptionD = q.OptionD,
                                       CorrectOption = q.CorrectOption
                                   },
                                   Studentname = username,
                                   AttemptDate = DateTime.Now,

                               }).ToListAsync();

        // Extract the exam and questions from the result
        var exam = questions.FirstOrDefault()?.Exam;
        var examQuestions = questions.Select(q => q.ExamQuestion).ToList();

        // Create an instance of ExamQuiz and set its properties
        var examQuiz = new ExamQuiz
        {
            SetExam = exam,
            examQuestions = examQuestions
        };

        return examQuiz;
    }

    [Authorize(Roles = nameof(Constant.Role.Student))]
    public async Task<ActionResult> Status()
    {

        string? userId = HttpContext.Session.GetString("UserId");

        if (!string.IsNullOrEmpty(userId))
        {
            int usr = int.Parse(userId);

            var query = await (from s in _context.ExamStatusus
                               join e in _context.SetExams on s.SetExamId equals e.Id
                               where s.UserId == usr
                               select new ExamStatus
                               {
                                   Id = s.Id,
                                   UserId = s.UserId,
                                   SetExamId = s.SetExamId,
                                   AttemptDate = s.AttemptDate,
                                   CompletedDate = s.CompletedDate,
                                   PercentageScore = s.PercentageScore,
                                   NoOfCorrectAnswer = s.NoOfCorrectAnswer,
                                   PassStatus = s.PassStatus,
                                   SetExam = new SetExam
                                   {
                                       Id = e.Id,
                                       AccessLevel = e.AccessLevel,
                                       ExamName = e.ExamName,
                                       PassPercentage = e.PassPercentage,
                                       QuestionCount = e.QuestionCount,
                                   }
                               }).OrderByDescending(c => c.AttemptDate).ToListAsync();

            return View(query);
        }
        else
        {
            return NotFound();
        }
    }

    [Authorize(Roles = nameof(Constant.Role.Student))]
    public async Task<ActionResult> Select()
    {

        string? userId = HttpContext.Session.GetString("UserId");

        if (!string.IsNullOrEmpty(userId))
        {
            int usr = int.Parse(userId);

            var result = await (from e in _context.SetExams
                                join ec in _context.EnrollCourses on e.CourseId equals ec.CourseId
                                join sc in _context.StudentCourses on ec.Id equals sc.EnrollCourseId
                                where !(_context.ExamStatusus.Any(es => es.UserId == usr && es.SetExamId == e.Id && es.PassStatus == true)) &&
                                      sc.CompletionDate != null && ec.StudentId == usr
                                select new SetExam
                                {
                                    ExamName = e.ExamName,
                                    PassPercentage = e.PassPercentage,
                                    AccessLevel = e.AccessLevel,
                                    Duration = e.Duration,
                                    QuestionCount = e.QuestionCount,
                                    CourseId = e.CourseId,
                                    Course = e.Course,
                                    Id = e.Id
                                }).ToListAsync();
            return View(result);
        }
        else
        {
            return NotFound();
        }
    }

    [Authorize(Roles = nameof(Constant.Role.Student))]
    public async Task<ActionResult> Certificate()
    {

        string? userId = HttpContext.Session.GetString("UserId");

        if (!string.IsNullOrEmpty(userId))
        {
            int usr = int.Parse(userId);

            var result = await (from e in _context.SetExams
                                join s in _context.ExamStatusus on e.Id equals s.SetExamId
                                where s.UserId == usr && s.PassStatus == true
                                select new ExamStatus
                                {
                                    Id = s.Id,
                                    UserId = s.UserId,
                                    SetExamId = s.SetExamId,
                                    AttemptDate = s.AttemptDate,
                                    CompletedDate = s.CompletedDate,
                                    PercentageScore = s.PercentageScore,
                                    NoOfCorrectAnswer = s.NoOfCorrectAnswer,
                                    PassStatus = s.PassStatus,
                                    SetExam = new SetExam
                                    {
                                        Id = e.Id,
                                        AccessLevel = e.AccessLevel,
                                        ExamName = e.ExamName,
                                        PassPercentage = e.PassPercentage,
                                        QuestionCount = e.QuestionCount,
                                    }
                                }).OrderByDescending(c => c.CompletedDate).ToListAsync();

            return View(result);
        }
        else
        {
            return NotFound();
        }
    }

    private async Task ExamQuestionsChild(long id)
    {
        //Delete Existing Student Group
        var examQuestion = await _context.ExamQuestions
              .Where(d => d.SetExamId == id)
              .ToListAsync(); // Select the entities

        if (examQuestion != null && examQuestion.Any())
        {
            _context.ExamQuestions.RemoveRange(examQuestion); // Remove the selected entities
            await _context.SaveChangesAsync(); // Save changes to the database
        }
    }

    [HttpGet]
    public async Task<ActionResult> LoadDeptSub(long courseId)
    {
        try
        {
            var deptName = await (from c in _context.Courses
                                  join d in _context.Departments on c.DepartmentId equals d.Id
                                  where c.Id == courseId
                                  select d.Name).FirstOrDefaultAsync();

            var subName = await (from c in _context.Courses
                                 join d in _context.Subjects on c.SubjectId equals d.Id
                                 where c.Id == courseId
                                 select d.Name).FirstOrDefaultAsync();

            return Json(new { success = true, deptName = deptName, subName = subName });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }

    [HttpPost]
    [Authorize(Roles = nameof(Constant.Role.Student))]
    public async Task<IActionResult> SubmitAnswers([FromBody] ExamSubmissionModel model)
    {
        try
        {
            // Retrieve the correct options for the questions in the set exam
            var correctOptions = await _context.ExamQuestions
                .Where(q => q.SetExamId == model.ExamId)
                .ToDictionaryAsync(q => q.Id, q => q.CorrectOption);

            // Compare the selected answers with the correct options and count the correct answers
            int correctAnswerCount = 0;
            foreach (var answer in model.SelectedAnswers)
            {
                if (correctOptions.TryGetValue(answer.QuestionId, out string? correctOption) && answer.SelectedOption == correctOption)
                {
                    correctAnswerCount++;
                }
            }

            // Calculate percentage score
            int totalQuestions = correctOptions.Count;
            double percentageScore = (double)correctAnswerCount / totalQuestions * 100;

            //Get pass percentage
            var setExam = await _context.SetExams
                .Where(q => q.Id == model.ExamId).FirstOrDefaultAsync();

            if (setExam != null)
            {
                // Determine pass/fail status
                bool passStatus = percentageScore >= setExam.PassPercentage;

                string? userId = HttpContext.Session.GetString("UserId");

                if (!string.IsNullOrEmpty(userId))
                {
                    int usr = int.Parse(userId);
                    // Insert exam status into the database
                    var examStatus = new ExamStatus
                    {
                        UserId = usr,
                        SetExamId = model.ExamId,
                        AttemptDate = DateTime.Now,
                        PercentageScore = (int)percentageScore,
                        NoOfCorrectAnswer = correctAnswerCount,
                        PassStatus = passStatus,
                        Active = true,
                        CompletedDate = DateTime.Now,
                        CreatedBy = usr,
                        CreatedDate = DateTime.Now,
                        RowGuid = Guid.NewGuid()
                    };

                    _context.ExamStatusus.Add(examStatus);
                    await _context.SaveChangesAsync();

                    //TempData["ExamStatusId"] = examStatus.Id;
                    return Json(new { success = true, examStatus = examStatus.Id });
                }
            }
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error in submitting answers." });
        }

        // Return a failure response
        return Json(new { success = false, message = "Error in submitting answers." });
    }

    [HttpGet]
    [Authorize(Roles = nameof(Constant.Role.Student))]
    public async Task<ActionResult> ExamResult(long examId)
    {
        try
        {
            var data = await _context.ExamStatusus.Include(c => c.SetExam).FirstOrDefaultAsync(c => c.Id == examId);

            string message = "Something went wrong!, check the status link under exam to know more.";

            var studentName = await _context.Users.Where(c => c.Id == examId).Select(c => c.FirstName).FirstOrDefaultAsync();

            if (data != null)
            {
                var teacherId = await _context.StudentGroups.Where(u => u.UserId == data.UserId).Select(u => u.TeacherId).FirstOrDefaultAsync();
                if (data.PassStatus)
                {
                    await _notificationService.SendToAdminAsync("Exam Passed", "Student " + studentName + " passed the exam  " + data.SetExam.ExamName + ".", "/enrollcourse/assign/" + data.UserId);
                    await _notificationService.SendToTeacherAsync(teacherId, "Exam Passed", "Student " + studentName + " passed the exam  " + data.SetExam.ExamName + ".", "/enrollcourse/assign/" + data.UserId);
                    message = "<h3>Congragulations.. You have <b><span class='text-success'>passed<span></b> the exam. Check the certificate menu to view.</h3>";
                }
                else
                {
                    await _notificationService.SendToAdminAsync("Exam Failed", "Student " + studentName + " failed the exam  " + data.SetExam.ExamName + ".", "/enrollcourse/assign/" + data.UserId);
                    await _notificationService.SendToTeacherAsync(teacherId, "Exam Failed", "Student " + studentName + " failed the exam  " + data.SetExam.ExamName + ".", "/enrollcourse/assign/" + data.UserId);
                    message = "<h4>Sorry.. You have <b><span class='text-danger'>failed<span></b> the exam. Do the course once again & retake the exam.</h4>";
                }
                return Json(new { success = true, message = message });
            }
            else
            {
                return Json(new { success = true, message = message });
            }
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = "An error occurred while updating the database." });
        }
    }
}
