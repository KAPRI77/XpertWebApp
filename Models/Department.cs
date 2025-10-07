using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class Department : BaseModel
{
    public int Id { get; set; }

    [Display(Name = "DepartmentName")]
    [StringLength(32, ErrorMessage = "DepartmentNameMaxLength")]
    [Required(ErrorMessage = "DepartmentNameRequired")]
    public required string Name { get; set; }

    public bool IsSpanish { get; set; } = false;

    public string Culture { get; set; } = "en";
}
