using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace XPertWebApp.Controllers
{
    public class StudentCourseController : Controller
	{
        private readonly MySqlServerDbContext _context;

        public StudentCourseController(MySqlServerDbContext context)
        {
            _context = context;
        }

        // GET: StudentCourse
        public async Task<ActionResult> Index()
        {
            return await LoadCourses(-1);
        }

        private async Task<ActionResult> LoadCourses(int courseStatus)
        {
            //Get userId from session
            string? userId = HttpContext.Session.GetString("UserId");
            if (!string.IsNullOrEmpty(userId))
            {
                int usr = int.Parse(userId);

                var query = (from sc in _context.StudentCourses
                                    join e in _context.EnrollCourses on sc.EnrollCourseId equals e.Id
                                    join c in _context.Courses on e.CourseId equals c.Id
                                    join d in _context.Departments on c.DepartmentId equals d.Id
                                    join s in _context.Subjects on c.SubjectId equals s.Id
                                    where e.StudentId == usr
                                    orderby e.AssignedDate descending
                                    select new AssignedCourseList
                                    {
                                        Id = sc.Id,
                                        CId = c.Id,
                                        CourseName = c.CourseName,
                                        CourseDesc = c.Description,
                                        CourseStatusId = sc.CourseStatusId,
                                        AssignedOn = e.AssignedDate,
                                        DepartmentName = d.Name,
                                        SubjectName = s.Name,
                                        Percentage = sc.Percentage,
                                        EnrollCourseId = e.Id,
                                        CompletedDate = sc.CompletionDate,
                                        ActiveDays = EF.Functions.DateDiffDay(e.AssignedDate, DateTime.Now)
                                    });

                if (courseStatus != -1) // Assuming -1 indicates to retrieve all data
                {
                    query = query.Where(sc => sc.CourseStatusId == courseStatus);
                }

                var result = await query.ToListAsync();
                return View(result);
            }
            else
            {
                return NotFound();
            }
        }

        public async Task<ActionResult> Assigned()
        {
            return await LoadCourses(1);
        }

        public async Task<ActionResult> Inprogress()
        {
            return await LoadCourses(2);
        }

        public async Task<ActionResult> Completed()
        {
            return await LoadCourses(3);
        }

        // GET: StudentCourse/Details/5
        public ActionResult Details(int id)
		{
			return View();
		}

		// GET: StudentCourse/Create
		public ActionResult Create()
		{
			return View();
		}

		// POST: StudentCourse/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Create(IFormCollection collection)
		{
			try
			{
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}

		// GET: StudentCourse/Edit/5
		public ActionResult Edit(int id)
		{
			return View();
		}

		// POST: StudentCourse/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(int id, IFormCollection collection)
		{
			try
			{
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}

		// GET: StudentCourse/Delete/5
		public ActionResult Delete(int id)
		{
			return View();
		}

		// POST: StudentCourse/Delete/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Delete(int id, IFormCollection collection)
		{
			try
			{
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}
	}
}
