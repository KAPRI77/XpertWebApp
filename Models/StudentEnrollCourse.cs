using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class StudentEnrollCourse
{  
    public int Id { get; set; }

    [Display(Name = "FirstName")]
    public string? FirstName { get; set; }
    [Display(Name = "LastName")]
    public string? LastName { get; set; }
    [Display(Name = "Department")]
    public string? Department { get; set; }
    [Display(Name = "Subjects")]
    public string? Subjects { get; set; }
}
