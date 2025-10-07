namespace XPertWebApp.Models;

public class StudentGroup : BaseModel
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TeacherId { get; set; }
    public int DepartmentId { get; set; }
    public int SubjectId { get; set; }
    public Department? Department { get; set; }
    public User? User { get; set; }
}