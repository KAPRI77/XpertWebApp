
using Humanizer.Localisation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XPertWebApp.Models;

public class User : BaseModel
{
    public int Id { get; set; }

    [Display(Name = "FirstName")]
    [StringLength(64, ErrorMessage = "FirstNameMaxLength")]
    [Required(ErrorMessage = "FirstNameRequired")]
    public required string FirstName { get; set; }

    [Display(Name = "LastName")]
    [StringLength(64, ErrorMessage = "LastNameMaxLength")]
    [Required(ErrorMessage = "LastNameRequired")]
    public required string LastName { get; set; }

    [Display(Name = "DisplayName")]
    [StringLength(32, ErrorMessage = "DisplayNameMaxLength")]
    [Required(ErrorMessage = "DisplayNameRequired")]
    public required string DisplayName { get; set; }

    [Display(Name = "Email")]
    [StringLength(64, ErrorMessage = "EmailMaxLength")]
    [EmailAddress]
    [Required(ErrorMessage = "EmailRequired")]
    public required string Email { get; set; }

    [Display(Name = "Phone")]
    [RegularExpression(@"^\d{10,15}$", ErrorMessage = "EnterValidPhoneNumber")]
    public long? Phone { get; set; }

    public string? PassKey { get; set; }
    public int? RoleId { get; set; }
	
    public bool? SubscribeWeb { get; set; } = false;
	
    public bool? SubscribeEmail { get; set; } = false;
	
    public string? StoreData { get; set; }

    [Display(Name = "IsApproved")]
    public bool? IsApproved { get; set; }

    public int? ImageFileId { get; set; }

    [NotMapped]
    public string? DeletionReason { get; set; }
}

public class TeacherUser
{
    public User? User { get; set; }

    [Display(Name = "Departments")]
    [MinLength(1, ErrorMessage = "SelectAtLeastOneDepartment")]
    [Required(ErrorMessage = "DepartmentNameRequired")]
    public string? SelectedDepartmentId { get; set; }

    [Display(Name = "Subjects")]
    [MinLength(1, ErrorMessage = "SelectAtLeastOneSubject")]
    [Required(ErrorMessage = "SubjectNameRequired")]
    public string? SelectedSubjectId { get; set; }}

public class StudentUser
{
    public User? User { get; set; }

    [Display(Name = "Teacher")]
    [Range(1, int.MaxValue, ErrorMessage = "SelectaTeacher")]
    public int SelectedTeachertId { get; set; }

    [Display(Name = "Department")]
    [Range(1, int.MaxValue, ErrorMessage = "SelectaDepartment")]
    public int SelectedDepartmentId { get; set; }

    [Display(Name = "Subjects")]
    [MinLength(1, ErrorMessage = "SelectatleastOneSubject")]
    public string? SelectedSubjectId { get; set; }

}

public class StudentUserView
{
    public int Id { get; set; }

    [Display(Name = "FirstName")]
    public string? FirstName { get; set; }

    [Display(Name = "LastName")]
    public string? LastName { get; set; }

    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Display(Name = "Phone")]
    public long? Phone { get; set; }

    [Display(Name = "Active")]
    public bool Active { get; set; }

    [Display(Name = "CreatedDate")]
    public DateTime? CreatedDate { get; set; }
}

public class TeacherUserView
{
    public int Id { get; set; }

    [Display(Name = "First Name")]
    public string? FirstName { get; set; }

    [Display(Name = "Last Name")]
    public string? LastName { get; set; }

    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Display(Name = "Phone")]
    public long? Phone { get; set; }

    [Display(Name = "Active")]
    public bool Active { get; set; }

    [Display(Name = "Created Date")]
    public DateTime? CreatedDate { get; set; }
}
