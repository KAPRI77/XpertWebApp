using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class CourseDetail : BaseModel
{

    [Display(Name = "Department: ")]
    public string? DepartmentName { get; set; }

    [Display(Name = "Subject: ")]
    public string? SubjectName { get; set; }

    [Display(Name = "Assigned Date: ")]
    public DateTime? AssignedDate { get; set; }

    public Course? Course { get; set; }
    public StudentCourse? StudentCourse { get; set; }
}
