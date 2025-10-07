using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models
{
    public class Profile : BaseModel
    {
        public int Id { get; set; }

        [Display(Name = "FirstName")]
        [StringLength(64, ErrorMessage = "FirstNameMaxLength")]
        [Required(ErrorMessage = "FirstNameRequired")]
        public string? FirstName { get; set; }

        [Display(Name = "LastName")]
        [StringLength(64, ErrorMessage = "LastNameMaxLength")]
        [Required(ErrorMessage = "LastNameRequired")]
        public string? LastName { get; set; }

        [Display(Name = "DisplayName")]
        [StringLength(32, ErrorMessage = "DisplayNameMaxLength")]
        [Required(ErrorMessage = "DisplayNameRequired")]
        public string? DisplayName { get; set; }

        [Display(Name = "Email")]
        [StringLength(64, ErrorMessage = "EmailMaxLength256.")]
        [EmailAddress]
        [Required(ErrorMessage = "EmailRequired")]
        public string? Email { get; set; }

        [Display(Name = "Phone")]
        [RegularExpression(@"^\d{10,15}$", ErrorMessage = "EnterValidPhoneNumber")]
        public long? Phone { get; set; }

        public string? PassKey { get; set; }
        public int? RoleId { get; set; }

        [Display(Name = "TeacherName")]   
        public string? TeacherName { get; set; }

        [Display(Name = "DepartmentName")]
        public string? DepartmentName { get; set; }

        [Display(Name = "Subject")]
        [Range(1, int.MaxValue, ErrorMessage = "SelectSubject")]
        public int SubjectId { get; set; }

        public Department? Department { get; set; }

        [Display(Name = "SelectedSubjects")]
        public string? SelectedSubjectId { get; set; }

        [Display(Name = "SelectedDepartments")]
        public string? SelectedDepartmentId { get; set; }

        [Display(Name = "SubscribeToEmailNotification")]
        public bool? SubscribeEmail { get; set; }

        [Display(Name = "SubscribeToWebNotification")]
        public bool? SubscribeWeb { get; set; }

        [Display(Name = "StoreData/Link")]
        [StringLength(1024, ErrorMessage = "StoreData/linkMaxLength")]
        public string? StoreData { get; set; }

        [Display(Name = "Role")]
        public string? Role { get; set; }

        [Display(Name = "CurrentPassword")]

        public string? CurrentPassword { get; set; }

        [Display(Name = "NewPassword")]
        public string? NewPassword { get; set; }

        [Display(Name = "ConfirmPassword")]
        public string? ConfirmPassword { get; set; }

        public int? ImageFileId { get; set; }
    }
}
