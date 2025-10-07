using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class AssignCourse : BaseModel
{
    public int Id { get; set; }

    [Display(Name = "FirstName")]
    public string? FirstName { get; set; }

    [Display(Name = "LastName")]
    public string? LastName { get; set; }

    [Display(Name = "Department")]
    public string? DepartmentName { get; set; }

    [Display(Name = "TeacherName")]
    public string? TeacherName { get; set; }

    public int DepartmentId { get; set; }

    [Display(Name = "Subject")]
    [Range(1, int.MaxValue, ErrorMessage = "SelectSubject")]
    public int SelectedSubjectId { get; set; }

    [Display(Name = "Courses")]
    [MinLength(1, ErrorMessage = "SelectCourse")]
    public int? SelectedCourseId { get; set; }
    public List<Course>? CourseList { get; set; }
    public List<StudentAssignedCourse>? StudentAssignedCourseList { get; set; }
    public List<StudentAssignedExam>? StudentAssignedExamList { get; set; }
}

public class StudentAssignedCourse
{
    public int? SerialNumber { get; set; }
    public long CId { get; set; } //Course Id
    public long StudentCourseId { get; set; } //Course Id
    public string? CourseId { get; set; }
    public string? CourseName { get; set; }
    public DateTime? AssignedOn { get; set; }
    public int? CourseStatusId { get; set; }
    public int? ActiveDays { get; set; }
    public DateTime? CompletedDate { get; set; }
}
