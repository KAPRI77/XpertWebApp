using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class StudentCourse : BaseModel
{
    public long Id { get; set; }
    public long EnrollCourseId { get; set; }
    public int CourseStatusId { get; set; }
    public int Percentage { get; set; }

    [Display(Name = "Remarks: ")]
    public string? Remarks { get; set; }

    [Display(Name = "Completion Date: ")]
    public DateTime? CompletionDate { get; set; }
}


public class AssignedCourseList
{
    public long Id { get; set; }

    public long EnrollCourseId { get; set; }
    public long CId { get; set; } //Course Id
    public int CourseStatusId { get; set; }
    public string? CourseCode { get; set; }
    public string? CourseName { get; set; }
    public string? CourseDesc { get; set; }
    public DateTime? AssignedOn { get; set; }
    public string? DepartmentName { get; set; }
    public string? SubjectName { get; set; }
    public int? Percentage { get; set; }
    public int? ActiveDays { get; set; }
    public DateTime? CompletedDate { get; set; }

    public string? UserEmail { get; set; }
    public string? FirstName { get; set; }
}


