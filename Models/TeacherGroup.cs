using System.ComponentModel.DataAnnotations.Schema;

namespace XPertWebApp.Models;

public class TeacherGroup : BaseModel
{
    public int Id { get; set; }

    [Column("UserId")] // Specify the column name here
    public int UserId { get; set; }
    public int DepartmentId { get; set; }
    public int SubjectId { get; set; }
    public Department? Department { get; set; }
    public User? User { get; set; }
}
