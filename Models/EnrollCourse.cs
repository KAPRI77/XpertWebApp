using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class EnrollCourse :BaseModel
{
    public long Id { get; set; }
    public int StudentId { get; set; }
    public long CourseId { get; set; }

    [Display(Name = "Assigned Date: ")]
    public DateTime AssignedDate { get; set; }
}
